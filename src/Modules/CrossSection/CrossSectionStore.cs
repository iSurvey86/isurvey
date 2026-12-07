using System.Text.Json;
using Autodesk.AutoCAD.DatabaseServices;

namespace iSurvey.Modules.CrossSection;

/// <summary>Lưu bộ mặt cắt ngang trong Named Objects Dictionary của bản vẽ.</summary>
public static class CrossSectionStore
{
    private const string DictName = "ISURVEY_CROSSSECTION";
    private const int Chunk = 1800;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = false,
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    public static List<CrossSectionRecord> Load(Database db)
    {
        var list = new List<CrossSectionRecord>();
        using var tr = db.TransactionManager.StartTransaction();
        var nod = (DBDictionary)tr.GetObject(db.NamedObjectsDictionaryId, OpenMode.ForRead);
        if (!nod.Contains(DictName))
        {
            tr.Commit();
            return list;
        }

        var dict = (DBDictionary)tr.GetObject(nod.GetAt(DictName), OpenMode.ForRead);
        foreach (var entry in dict)
        {
            if (tr.GetObject(entry.Value, OpenMode.ForRead) is not Xrecord record || record.Data is null)
                continue;
            var text = ReadText(record.Data);
            if (text.Length == 0)
                continue;
            try
            {
                var item = JsonSerializer.Deserialize<CrossSectionRecord>(text, Json);
                if (item is null || string.IsNullOrWhiteSpace(item.Id))
                    continue;
                item.Name ??= "";
                item.RouteId ??= "";
                item.EntityHandles ??= new List<string>();
                item.Options ??= new CrossSectionOptions();
                CrossSectionSettingsStore.Normalize(item.Options);
                list.Add(item);
            }
            catch (JsonException)
            {
            }
        }

        tr.Commit();
        list.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
        return list;
    }

    public static CrossSectionRecord? FindByRouteId(Database db, string routeId)
    {
        if (string.IsNullOrWhiteSpace(routeId))
            return null;
        foreach (var item in Load(db))
        {
            if (string.Equals(item.RouteId, routeId, StringComparison.OrdinalIgnoreCase))
                return item;
        }

        return null;
    }

    public static CrossSectionRecord? FindByHandle(Database db, string handleText)
    {
        if (string.IsNullOrWhiteSpace(handleText))
            return null;
        foreach (var item in Load(db))
        {
            foreach (var h in item.EntityHandles)
            {
                if (string.Equals(h, handleText, StringComparison.OrdinalIgnoreCase))
                    return item;
            }
        }

        return null;
    }

    public static void Save(Database db, CrossSectionRecord record)
    {
        iSurvey.Modules.Tuyen.RouteDynamicUpdater.InvalidateRouteCache(db);
        using var tr = db.TransactionManager.StartTransaction();
        var dict = EnsureDict(tr, db);
        var json = JsonSerializer.Serialize(record, Json);
        var values = new ResultBuffer();
        for (var i = 0; i < json.Length; i += Chunk)
        {
            var take = Math.Min(Chunk, json.Length - i);
            values.Add(new TypedValue((int)DxfCode.Text, json.Substring(i, take)));
        }

        if (!dict.IsWriteEnabled)
            dict.UpgradeOpen();
        if (dict.Contains(record.Id))
        {
            var xrec = (Xrecord)tr.GetObject(dict.GetAt(record.Id), OpenMode.ForWrite);
            xrec.Data = values;
        }
        else
        {
            var xrec = new Xrecord { Data = values };
            dict.SetAt(record.Id, xrec);
            tr.AddNewlyCreatedDBObject(xrec, true);
        }

        tr.Commit();
    }

    public static bool Remove(Database db, string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;
        iSurvey.Modules.Tuyen.RouteDynamicUpdater.InvalidateRouteCache(db);
        using var tr = db.TransactionManager.StartTransaction();
        var nod = (DBDictionary)tr.GetObject(db.NamedObjectsDictionaryId, OpenMode.ForRead);
        if (!nod.Contains(DictName))
        {
            tr.Commit();
            return false;
        }

        var dict = (DBDictionary)tr.GetObject(nod.GetAt(DictName), OpenMode.ForWrite);
        if (!dict.Contains(id))
        {
            tr.Commit();
            return false;
        }

        dict.Remove(id);
        tr.Commit();
        return true;
    }

    private static DBDictionary EnsureDict(Transaction tr, Database db)
    {
        var nod = (DBDictionary)tr.GetObject(db.NamedObjectsDictionaryId, OpenMode.ForRead);
        if (nod.Contains(DictName))
            return (DBDictionary)tr.GetObject(nod.GetAt(DictName), OpenMode.ForRead);
        nod.UpgradeOpen();
        var dict = new DBDictionary();
        nod.SetAt(DictName, dict);
        tr.AddNewlyCreatedDBObject(dict, true);
        return dict;
    }

    private static string ReadText(ResultBuffer data)
    {
        var text = "";
        foreach (TypedValue value in data)
        {
            if (value.TypeCode == (int)DxfCode.Text && value.Value is string part)
                text += part;
        }

        return text;
    }
}
