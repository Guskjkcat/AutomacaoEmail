using SendEmail;

var outlook = new Email("smtp.office365.com", "", "");

outlook.SendEmail(
emailsTo: new List<string>
{
    ""
},
subject: "Teste",
body: "Segue Anexo",
attachments: new List<string>
{
    @"C:\Users\"
});
