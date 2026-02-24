using task2.Models;

namespace task2.Interfaces;

public interface IMemberService
{
    List<Member> GetAll();
    Member? GetById(int id);
    void Add(Member member);
}