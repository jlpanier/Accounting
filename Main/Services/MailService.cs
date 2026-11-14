using MailKit.Net.Smtp;
using MimeKit;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Main.Services
{
    public class MailService : Main.Services.IMailService
    {
        /// <summary>
        /// paramètre google: https://myaccount.google.com/apppasswords
        /// </summary>
        /// <returns></returns>
        public async Task SendMailAsync()
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(Business.Settings.Instance.noreply, Business.Settings.Instance.Email));
            message.To.Add(new MailboxAddress("Moi même", Business.Settings.Instance.SentTo));
            message.Subject = $"Backup de l'application accounting";

            var builder = new BodyBuilder
            {
                TextBody = $"cf. pièce jointe."
            };

            if (App.Current is App application)
            {
                string nameApplication = Business.Settings.Instance.Name.Replace(" ", "_");
                var files = System.IO.Directory.GetFiles(application.FilePath, $"{nameApplication}*.zip");
                foreach (var file in files)
                {
                    File.Delete(file);
                }
#if ANDROID
                var filename = $"{nameApplication}_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.zip";
                string zipFile = Path.Combine(DownloadFolderService.GetDownloadFolder(), Path.GetFileName(filename));

                if (File.Exists(zipFile))
                {
                    File.Delete(zipFile);
                }

                System.IO.Compression.ZipFile.CreateFromDirectory(application.AppPath, zipFile);
                if (File.Exists(zipFile))
                {
                    builder.Attachments.Add(zipFile);
                }
#endif
            }
            //// Ajout des PDF
            //foreach (var pdfFile in pdfFiles)
            //{
            //    if (File.Exists(pdfFile))
            //    {
            //        builder.Attachments.Add(pdfFile);
            //    }
            //}
            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();

            client.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) =>
            {
                if (sslPolicyErrors == SslPolicyErrors.None)
                    return true;

                var cert2 = certificate as X509Certificate2;

                if (cert2 != null &&
                    cert2.Subject.Contains("smtp.gmail.com"))
                {
                    return true;
                }

                return false;
            };

            await client.ConnectAsync(
                "smtp.gmail.com",
                587,
                MailKit.Security.SecureSocketOptions.StartTls);


            // Vérifiez : https://myaccount.google.com/security
            // Dans Connexion à Google, regardez l'état de : Validation en deux étapes
            // https://myaccount.google.com/apppasswords
            await client.AuthenticateAsync(Business.Settings.Instance.Email, Business.Settings.Instance.Pwd);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
