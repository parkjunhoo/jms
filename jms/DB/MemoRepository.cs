using System;
using System.Data;
using System.Data.SQLite;

public class MemoRepository
{
    private readonly DBHelper _db;

    public MemoRepository(DBHelper db)
    {
        _db = db;

        string createTableSql = @"CREATE TABLE IF NOT EXISTS MemoTable (
                          Id INTEGER PRIMARY KEY AUTOINCREMENT,
                          Content TEXT,
                          BackgroundColor TEXT DEFAULT 'LightYellow',
                          FontName TEXT DEFAULT '맑은 고딕',
                          FontSize INTEGER DEFAULT 10
                       )";

        // FontColor 컬럼 없으면 추가
        _db.EnsureTable(
            createTableSql,
            checkColumnName: "FontColor",
            alterSql: "ALTER TABLE MemoTable ADD COLUMN FontColor TEXT DEFAULT 'Black';"
        );
    }

    public DataTable GetMemos()
    {
        string sql = "SELECT Id, Content, BackgroundColor, FontName, FontSize, FontColor FROM MemoTable ORDER BY Id DESC";
        return _db.ExecuteDataTable(sql);
    }

    public int InsertMemo(string content, string bgColor = "LightYellow", string fontName = "맑은 고딕", int fontSize = 10, string fontColor = "Black")
    {
        string sql = @"INSERT INTO MemoTable (Content, BackgroundColor, FontName, FontSize, FontColor) 
                       VALUES (@content, @bg, @font, @size, @fcolor); 
                       SELECT last_insert_rowid();";

        return Convert.ToInt32(_db.ExecuteScalar(sql,
            new SQLiteParameter("@content", content),
            new SQLiteParameter("@bg", bgColor),
            new SQLiteParameter("@font", fontName),
            new SQLiteParameter("@size", fontSize),
            new SQLiteParameter("@fcolor", fontColor)));
    }

    public void UpdateMemo(int id, string content, string bgColor, string fontName, int fontSize, string fontColor)
    {
        string sql = @"UPDATE MemoTable
                       SET Content = @content,
                           BackgroundColor = @bgColor,
                           FontName = @fontName,
                           FontSize = @fontSize,
                           FontColor = @fontColor
                       WHERE Id = @id";

        _db.ExecuteNonQuery(sql,
            new SQLiteParameter("@content", content),
            new SQLiteParameter("@bgColor", bgColor),
            new SQLiteParameter("@fontName", fontName),
            new SQLiteParameter("@fontSize", fontSize),
            new SQLiteParameter("@fontColor", fontColor),
            new SQLiteParameter("@id", id));
    }

    public void DeleteMemo(int id)
    {
        string sql = "DELETE FROM MemoTable WHERE Id=@id";
        _db.ExecuteNonQuery(sql, new SQLiteParameter("@id", id));
    }
}
