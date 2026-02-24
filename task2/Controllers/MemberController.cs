using Microsoft.AspNetCore.Mvc;
using task2.Interfaces;
using task2.Models;

namespace task2.Controllers;

[Route("members")]
[ApiController]
public class MembersController : ControllerBase
{
    private readonly IMemberService memberService;

    public MembersController(IMemberService memberService)
    {
        this.memberService = memberService;
    }

    
    [HttpGet]
    public IActionResult GetAllMembers()
    {
        var members = memberService.GetAll();
        return Ok(members);
    }


    [HttpGet("{id}")]
    public IActionResult GetMemberById(int id)
    {
        var member = memberService.GetById(id);

        if (member == null)
            return NotFound();

        return Ok(member);
    }

    
    [HttpPost]
    public IActionResult AddMember(Member member)
    {
        memberService.Add(member);
        return Ok(member);
    }
}