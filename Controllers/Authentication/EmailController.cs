// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;
using System.Collections.Generic;

namespace RctDataFeed10.Api.Controllers.Authentication;

[ApiController]
[Route("api/email")]
[Authorize(Policy = "ApiAccess")]
public class EmailController : ControllerBase
{
    private readonly GraphServiceClient graphClient;

    public EmailController(GraphServiceClient graphClient) =>
        this.graphClient = graphClient;

    // POST /email/send
    [HttpPost("send")]
    public async Task<IActionResult> Send()
    {
        try
        {
            var message = new Message
            {
                Subject = "Test",
                Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = "<b>Hello</b>"
                },
                ToRecipients = new List<Recipient>
                {
                    new Recipient
                    {
                        EmailAddress = new EmailAddress { Address = "recipient@example.com" }
                    }
                }
            };

            // Microsoft.Graph v4 pattern
            await this.graphClient.Me.SendMail(message, SaveToSentItems: true)
                                   .Request()
                                   .PostAsync();

            return Ok();
        }
        catch (Exception ex)
        {
            // Optionally log ex via your logging broker if injected
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}