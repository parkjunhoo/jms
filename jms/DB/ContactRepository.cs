using System;
using System.Data;
using System.Data.SQLite;

namespace jms.DB
{
    public class ContactRepository
    {
        private readonly DBHelper _db;

        public ContactRepository(DBHelper db)
        {
            _db = db;

            string createGroupSql = @"CREATE TABLE IF NOT EXISTS ContactGroup (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    GroupName TEXT NOT NULL
                                 )";

            string createContactSql = @"CREATE TABLE IF NOT EXISTS Contact (
                                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                      Name TEXT NOT NULL,
                                      Phone TEXT NOT NULL,
                                      Memo TEXT,                      -- 추가
                                      GroupId INTEGER,
                                      FOREIGN KEY(GroupId) REFERENCES ContactGroup(Id) ON DELETE SET NULL
                                   )";

            _db.ExecuteNonQuery(createGroupSql);
            _db.ExecuteNonQuery(createContactSql);
        }

        // === 그룹 ===
        public DataTable GetGroups()
        {
            return _db.ExecuteDataTable("SELECT Id, GroupName FROM ContactGroup ORDER BY GroupName ASC");
        }

        public int InsertGroup(string groupName)
        {
            string sql = "INSERT INTO ContactGroup (GroupName) VALUES (@name); SELECT last_insert_rowid();";
            return Convert.ToInt32(_db.ExecuteScalar(sql, new SQLiteParameter("@name", groupName)));
        }

        public void UpdateGroup(int id, string groupName)
        {
            string sql = "UPDATE ContactGroup SET GroupName=@name WHERE Id=@id";
            _db.ExecuteNonQuery(sql,
                new SQLiteParameter("@name", groupName),
                new SQLiteParameter("@id", id));
        }

        public void DeleteGroup(int id)
        {
            string sql = "DELETE FROM ContactGroup WHERE Id=@id";
            _db.ExecuteNonQuery(sql, new SQLiteParameter("@id", id));
        }

        // === 연락처 ===
        public DataTable GetContacts()
        {
            string sql = @"SELECT c.Id, c.Name, c.Phone, c.Memo, c.GroupId, g.GroupName
                       FROM Contact c
                       LEFT JOIN ContactGroup g ON c.GroupId = g.Id
                       ORDER BY c.Name ASC";
            return _db.ExecuteDataTable(sql);
        }

        public int InsertContact(string name, string phone, string memo = "", int? groupId = null)
        {
            string sql = @"INSERT INTO Contact (Name, Phone, Memo, GroupId)
                       VALUES (@name, @phone, @memo, @groupId);
                       SELECT last_insert_rowid();";

            return Convert.ToInt32(_db.ExecuteScalar(sql,
                new SQLiteParameter("@name", name),
                new SQLiteParameter("@phone", phone),
                new SQLiteParameter("@memo", memo ?? ""),
                new SQLiteParameter("@groupId", (object)groupId ?? DBNull.Value)));
        }

        public void UpdateContact(int id, string name, string phone, string memo, int? groupId)
        {
            string sql = @"UPDATE Contact
                       SET Name=@name, Phone=@phone, Memo=@memo, GroupId=@groupId
                       WHERE Id=@id";

            _db.ExecuteNonQuery(sql,
                new SQLiteParameter("@name", name),
                new SQLiteParameter("@phone", phone),
                new SQLiteParameter("@memo", memo ?? ""),
                new SQLiteParameter("@groupId", (object)groupId ?? DBNull.Value),
                new SQLiteParameter("@id", id));
        }

        public void DeleteContact(int id)
        {
            string sql = "DELETE FROM Contact WHERE Id=@id";
            _db.ExecuteNonQuery(sql, new SQLiteParameter("@id", id));
        }

        // 그룹 이름 중복 여부 확인
public bool GroupExists(string groupName)
{
    string sql = "SELECT COUNT(*) FROM ContactGroup WHERE LOWER(GroupName) = LOWER(@name)";
    int count = Convert.ToInt32(_db.ExecuteScalar(sql, new SQLiteParameter("@name", groupName)));
    return count > 0;
}

// 그룹 이름 가져오기 (Id → Name)
public string GetGroupName(int groupId)
{
    string sql = "SELECT GroupName FROM ContactGroup WHERE Id=@id";
    object result = _db.ExecuteScalar(sql, new SQLiteParameter("@id", groupId));
    return result?.ToString();
}

// 특정 그룹의 연락처 가져오기
public DataTable GetContactsByGroup(int? groupId)
{
    string sql = @"SELECT c.Id, c.Name, c.Phone, c.Memo, c.GroupId, g.GroupName
                   FROM Contact c
                   LEFT JOIN ContactGroup g ON c.GroupId = g.Id
                   WHERE (@groupId IS NULL AND c.GroupId IS NULL)
                      OR (c.GroupId = @groupId)
                   ORDER BY c.Name ASC";

    return _db.ExecuteDataTable(sql, new SQLiteParameter("@groupId", (object)groupId ?? DBNull.Value));
}

    }
}