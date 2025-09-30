using jms.DB.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jms.DB.Repository
{
    public class MemoRepository
    {
        private readonly AppDbContext _context;

        public MemoRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Memo> SelectAll() => _context.Memo.ToList();
        public void Insert(Memo memo)
        {
            _context.Memo.Add(memo);
            _context.SaveChanges();
        }
    }
}
