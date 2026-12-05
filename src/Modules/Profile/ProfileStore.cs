using System.Text.Json;
using Autodesk.AutoCAD.DatabaseServices;

namespace iSurvey.Modules.Profile;

/// <summary>Lưu mặt cắt dọc trong Named Objects Dictionary của bản vẽ.</summary>
public static class ProfileStore
{
    private const string DictName = "ISURVEY_PROFILE";
    private const int Chunk = 1800;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = false
    };

    public static List<ProfileRecord> Load(Database db)
    {
        var list = new List<ProfileRecord>();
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
                var profile = JsonSerializer.Deserialize<ProfileRecord>(text, Json);
                if (profile is null || string.IsNullOrWhiteSpace(profile.Id))
                    continue;
                profile.Name ??= "";
                profile.RouteId ??= "";
                profile.EntityHandles ??= new List<string>();
                if (profile.Rows is null || profile.Rows.Count == 0)
                    profile.Rows = ProfileBandRow.CreateDefaultList();
                if (profile.VerticalScale <= 0)
                    profile.VerticalScale = 100;
                if (profile.HorizontalScale <= 0)
                    profile.HorizontalScale = 1000;
                if (profile.LabelWidth <= 0)
                    profile.LabelWidth = 250;
                if (profile.LabelInset <= 0)
                    profile.LabelInset = 40;
                if (profile.HeaderClearance < 0)
                    profile.HeaderClearance = 10;
                if (profile.ProfileTextHeight <= 0)
                    profile.ProfileTextHeight = 12;
                list.Add(profile);
            }
            catch (JsonException)
            {
            }
        }

        tr.Commit();
        list.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
        return list;
    }

    public static void Save(Database db, ProfileRecord profile)
    {
        iSurvey.Modules.Tuyen.RouteDynamicUpdater.InvalidateRouteCache(db);
        using var tr = db.TransactionManager.StartTransaction();
        var dict = EnsureDict(tr, db);
        var json = JsonSerializer.Serialize(profile, Json);
        var values = new ResultBuffer();
        for (var i = 0; i < json.Length; i += Chunk)
        {
            var take = Math.Min(Chunk, json.Length - i);
            values.Add(new TypedValue((int)DxfCode.Text, json.Substring(i, take)));
        }

        if (!dict.IsWriteEnabled)
            dict.UpgradeOpen();
        if (dict.Contains(profile.Id))
        {
            var record = (Xrecord)tr.GetObject(dict.GetAt(profile.Id), OpenMode.ForWrite);
            record.Data = values;
        }
        else
        {
            var record = new Xrecord { Data = values };
            dict.SetAt(profile.Id, record);
            tr.AddNewlyCreatedDBObject(record, true);
        }

        tr.Commit();
    }

    /// <summary>Xóa bản ghi mặt cắt khỏi NOD. Không đụng entity trên bản vẽ (gọi EraseHandles trước nếu cần).</summary>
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
