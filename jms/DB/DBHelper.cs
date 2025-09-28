using System;
using System.Data;
using System.Data.SQLite;

public class DBHelper
{
    private string _connectionString;

    public DBHelper(string dbPath = "memo.db")
    {
        _connectionString = $"Data Source={dbPath};Version=3;";
    }

    public void EnsureTable(string createTableSql, string checkColumnName = null, string alterSql = null)
    {
        using (var conn = new SQLiteConnection(_connectionString))
        {
            conn.Open();

            // 테이블 생성
            using (var cmd = new SQLiteCommand(createTableSql, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // 컬럼 확인 후 없으면 ALTER
            if (!string.IsNullOrEmpty(checkColumnName) && !string.IsNullOrEmpty(alterSql))
            {
                string checkColumnSql = "PRAGMA table_info(MemoTable);";
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    bool hasColumn = false;
                    while (reader.Read())
                    {
                        if (reader["name"].ToString() == checkColumnName)
                        {
                            hasColumn = true;
                            break;
                        }
                    }

                    if (!hasColumn)
                    {
                        using (var alterCmd = new SQLiteCommand(alterSql, conn))
                        {
                            alterCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }

    public DataTable ExecuteDataTable(string sql, params SQLiteParameter[] parameters)
    {
        using (var conn = new SQLiteConnection(_connectionString))
        {
            conn.Open();
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (var adapter = new SQLiteDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }

    public object ExecuteScalar(string sql, params SQLiteParameter[] parameters)
    {
        using (var conn = new SQLiteConnection(_connectionString))
        {
            conn.Open();
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteScalar();
            }
        }
    }

    public int ExecuteNonQuery(string sql, params SQLiteParameter[] parameters)
    {
        using (var conn = new SQLiteConnection(_connectionString))
        {
            conn.Open();
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
