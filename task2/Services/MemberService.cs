using task2.Interfaces;
using task2.Models;

namespace task2.Services;

public class MemberService : IMemberService
{
    private static readonly List<Member> _members = new()
    {
        new Member { Id = 1, FullName = "yussuf samir", MembershipType = "Monthly" },
        new Member { Id = 2, FullName = "judy ahmed", MembershipType = "Annual" }
    };

    private static int _nextId = 3;
    public List<Member> GetAll() => _members;

    public Member? GetById(int id) => _members.FirstOrDefault(m => m.Id == id);

    public void Add(Member member)
    {
        member.Id = _nextId++;
        _members.Add(member);
    }
}