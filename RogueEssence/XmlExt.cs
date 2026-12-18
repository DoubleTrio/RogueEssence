using System.Xml;

namespace RogueEssence
{
    public static class XmlExt
    {
        public static XmlNode AppendInnerTextChild(this XmlNode parentNode, XmlDocument doc, string name, string text)
        {
            XmlNode node = doc.CreateElement(name);
            node.InnerText = text;
            parentNode.AppendChild(node);
            return node;
        }

        public static string InnerTextWithDefault(XmlNode parentNode, string name, string default_val)
        {
            XmlNode node = parentNode.SelectSingleNode(name);
            if (node != null)
                return node.InnerText;
            else
                return default_val;
        }
    }
}
