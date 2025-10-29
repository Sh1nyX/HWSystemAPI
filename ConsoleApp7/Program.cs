using System;
using System.Net;
using System.Net.Mail;
using RestSharp;
using Newtonsoft.Json.Linq;

class Program
{
	static void Main()
	{
		string apiKey = "fde25248"; 
		Console.Write("Enter film name: ");
		string title = Console.ReadLine();

		var client = new RestClient("http://www.omdbapi.com/");
		var request = new RestRequest();
		request.AddParameter("apikey", apiKey);
		request.AddParameter("t", title);

		var response = client.Execute(request);
		JObject json = JObject.Parse(response.Content);

		if (json["Response"]?.ToString() == "False")
		{
			Console.WriteLine("Film not found");
			return;
		}

		Console.WriteLine("\nFilm Info:");
		Console.WriteLine($"Title: {json["Title"]}");
		Console.WriteLine($"Year: {json["Year"]}");
		Console.WriteLine($"Genre: {json["Genre"]}");
		Console.WriteLine($"Director: {json["Director"]}");
		Console.WriteLine($"Actors: {json["Actors"]}");
		Console.WriteLine($"IMDBRating: {json["imdbRating"]}");
		Console.WriteLine($"Description: {json["Plot"]}");

		string htmlBody = $@"
        <html>
        <body style='font-family:Segoe UI;'>
            <h2>Film info: {json["Title"]}</h2>
            <p><b>Year:</b> {json["Year"]}</p>
            <p><b>Genre:</b> {json["Genre"]}</p>
            <p><b>Director:</b> {json["Director"]}</p>
            <p><b>Actors:</b> {json["Actors"]}</p>
            <p><b>IMDBRating:</b> {json["imdbRating"]}</p>
            <p><b>Description:</b> {json["Plot"]}</p>
            <img src='{json["Poster"]}' alt='Poster' style='width:200px;margin-top:10px;border-radius:8px;'>
        </body>
        </html>";

		Console.WriteLine("\nEnter sender Gmail adress:");
		string senderEmail = Console.ReadLine();
		Console.WriteLine("Enter gmail password:");
		string senderPassword = Console.ReadLine();

		try
		{
			var mail = new MailMessage();
			mail.From = new MailAddress(senderEmail);
			mail.To.Add("contrzone2020@gmail.com"); 
			mail.Subject = $"Film Info: {json["Title"]}";
			mail.Body = htmlBody;
			mail.IsBodyHtml = true;

			var smtp = new SmtpClient("smtp.gmail.com", 587);
			smtp.EnableSsl = true;
			smtp.Credentials = new NetworkCredential(senderEmail, senderPassword);
			smtp.Send(mail);

			Console.WriteLine("Email Sent!");
		}
		catch (Exception ex)
		{
			Console.WriteLine("Sending error:");
			Console.WriteLine(ex.Message);
		}
	}
}
