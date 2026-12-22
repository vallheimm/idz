using System.Net;
using System.Text;
using System.Xml;
using HtmlAgilityPack;

namespace FileLibrary
{

    public interface ILoader
    {
        string Load(string path);
    }

    public interface ISaver
    {
        void Save(string text, string path);
    }

    public interface IFileFactory
    {
        ILoader CreateLoader();
        ISaver CreateSaver();
    }

    public class HTMLSaver : ISaver
    {
        public void Save(string text, string path)
        {
            StringBuilder html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset=\"UTF-8\">");
            html.AppendLine("<title>Document</title>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");

            string[] paragraphs = text.Split(
                new string[] { "\r\n", "\n", "\r" },
                StringSplitOptions.None
            );

            foreach (string paragraph in paragraphs)
            {
                html.AppendLine(
                    "<p>" + WebUtility.HtmlEncode(paragraph) + "</p>"
                );
            }

            html.AppendLine("</body>");
            html.AppendLine("</html>");

            File.WriteAllText(path, html.ToString());
        }
    }

    public class TXTSaver : ISaver
    {
        public void Save(string text, string path)
        {
            File.WriteAllText(path, text);
        }
    }

    public class BINSaver : ISaver
    {
        public void Save(string text, string path)
        {
            using (BinaryWriter writer = new BinaryWriter(
                File.Open(path, FileMode.Create)))
            {
                writer.Write(text);
            }
        }
    }

    public class HTMLLoader : ILoader
    {
        public string Load(string path)
        {
            HtmlDocument document = new HtmlDocument();

            document.Load(path);

            HtmlNode body = document.DocumentNode
                .SelectSingleNode("//body")
                ?? document.DocumentNode;

            StringBuilder text = new StringBuilder();

            ReadNode(body, text);

            return text.ToString().TrimEnd('\r', '\n');
        }

        private void ReadNode(HtmlNode node, StringBuilder text)
        {
            if (node.Name == "head" ||
                node.Name == "script" ||
                node.Name == "style")
            {
                return;
            }

            if (node.NodeType == HtmlNodeType.Text)
            {
                string value = HtmlEntity.DeEntitize(node.InnerText);

                if (!string.IsNullOrWhiteSpace(value) ||
                    (!value.Contains('\n') && !value.Contains('\r')))
                {
                    text.Append(value);
                }

                return;
            }

            if (node.Name == "br")
            {
                text.AppendLine();
                return;
            }

            foreach (HtmlNode child in node.ChildNodes)
            {
                ReadNode(child, text);
            }

            if (node.Name == "p")
            {
                text.AppendLine();
            }
        }
    }

    public class TXTLoader : ILoader
    {
        public string Load(string path)
        {
            return File.ReadAllText(path);
        }
    }

    public class BINLoader : ILoader
    {
        public string Load(string path)
        {
            using (BinaryReader reader = new BinaryReader(
                File.Open(path, FileMode.Open)))
            {
                return reader.ReadString();
            }
        }
    }

    public class HTMLFactory : IFileFactory
    {
        public ISaver CreateSaver()
        {
            return new HTMLSaver();
        }

        public ILoader CreateLoader()
        {
            return new HTMLLoader();
        }
    }

    public class TXTFactory : IFileFactory
    {
        public ISaver CreateSaver()
        {
            return new TXTSaver();
        }

        public ILoader CreateLoader()
        {
            return new TXTLoader();
        }
    }

    public class BINFactory : IFileFactory
    {
        public ISaver CreateSaver()
        {
            return new BINSaver();
        }

        public ILoader CreateLoader()
        {
            return new BINLoader();
        }
    }

    public static class FactoryProvider
    {
        public static IFileFactory GetFactory(string path)
        {
            string extension = Path.GetExtension(path).ToLower();

            switch (extension)
            {
                case ".html":
                    return new HTMLFactory();

                case ".txt":
                    return new TXTFactory();

                case ".bin":
                    return new BINFactory();

                default:
                    throw new NotSupportedException(
                        "Невідомий формат файлу"
                    );
            }
        }
    }
}

