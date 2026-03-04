using task2.Interfaces;
using task2.Models;
using task2.Data;
using Microsoft.EntityFrameworkCore;

namespace task2.Services;

public class MemberService : IMemberService
{
    private readonly AppDbContext _context;

    public MemberService(AppDbContext context)
    {
        _context = context;
    }

    public List<Member> GetAll()
    {
        return _context.Members.ToList();
    }

    public Member? GetById(int id)
    {
        return _context.Members.FirstOrDefault(m => m.Id == id);
    }

    public void Add(Member member)
    {
        _context.Members.Add(member);
        _context.SaveChanges();
    }
}