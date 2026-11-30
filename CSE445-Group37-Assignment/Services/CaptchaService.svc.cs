using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace CSE445_Group37_Assignment.Services
{
    // Work by: Dara
    public class CaptchaService : ICaptchaService
    {
        // Characters used in the code. Leaves out ones that look alike (0/O, 1/I/L).
        private const string Chars = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
        private const int CodeLength = 5;

        // How long a captcha stays valid.
        private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

        // Codes waiting to be checked: token -> (code, time created).
        // Static so it is shared by all calls to the service.
        private static readonly Dictionary<string, Tuple<string, DateTime>> Pending =
            new Dictionary<string, Tuple<string, DateTime>>();
        private static readonly object Lock = new object();
        private static readonly Random Rng = new Random();

        public CaptchaResult GetCaptcha()
        {
            string code = RandomCode();
            string token = Guid.NewGuid().ToString("N");

            lock (Lock)
            {
                RemoveExpired();
                Pending[token] = Tuple.Create(code, DateTime.UtcNow);
            }

            return new CaptchaResult
            {
                Token = token,
                ImageBase64 = DrawImage(code)
            };
        }

        public bool VerifyCaptcha(string token, string answer)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(answer))
            {
                return false;
            }

            Tuple<string, DateTime> entry;
            lock (Lock)
            {
                if (!Pending.TryGetValue(token, out entry))
                {
                    return false; // unknown, already used, or expired
                }
                Pending.Remove(token); // one try per captcha
            }

            if (DateTime.UtcNow - entry.Item2 > Lifetime)
            {
                return false;
            }

            // Not case-sensitive, ignores spaces around the answer.
            return string.Equals(entry.Item1, answer.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        // Makes a random code like "K7RT4".
        private static string RandomCode()
        {
            char[] code = new char[CodeLength];
            lock (Lock)
            {
                for (int i = 0; i < CodeLength; i++)
                {
                    code[i] = Chars[Rng.Next(Chars.Length)];
                }
            }
            return new string(code);
        }

        // Draws the code with some noise lines and returns it as a base64 PNG.
        private static string DrawImage(string code)
        {
            using (Bitmap bmp = new Bitmap(160, 50))
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font font = new Font("Arial", 24, FontStyle.Bold))
            using (MemoryStream ms = new MemoryStream())
            {
                g.Clear(Color.White);

                lock (Lock)
                {
                    // Noise lines
                    for (int i = 0; i < 6; i++)
                    {
                        g.DrawLine(Pens.LightGray,
                            Rng.Next(160), Rng.Next(50), Rng.Next(160), Rng.Next(50));
                    }

                    // Each character at a slightly random height
                    for (int i = 0; i < code.Length; i++)
                    {
                        g.DrawString(code[i].ToString(), font, Brushes.Black,
                            10 + i * 28, Rng.Next(2, 12));
                    }
                }

                bmp.Save(ms, ImageFormat.Png);
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        // Deletes captchas older than Lifetime. Caller must hold Lock.
        private static void RemoveExpired()
        {
            List<string> old = new List<string>();
            foreach (var pair in Pending)
            {
                if (DateTime.UtcNow - pair.Value.Item2 > Lifetime)
                {
                    old.Add(pair.Key);
                }
            }
            foreach (string key in old)
            {
                Pending.Remove(key);
            }
        }
    }
}
