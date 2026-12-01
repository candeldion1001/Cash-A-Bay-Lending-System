using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using LendingSystem.Core;

namespace LendingSystem.Data
{
    public sealed class BorrowerXmlRepository : IBorrowerRepository
    {
        private readonly string filePath;

        public BorrowerXmlRepository()
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CashABayLendingSystem");
            Directory.CreateDirectory(folder);
            filePath = Path.Combine(folder, "borrowers.xml");
        }

        public IList<BorrowerProfile> LoadAll()
        {
            if (!File.Exists(filePath)) return new List<BorrowerProfile>();
            using (var stream = File.OpenRead(filePath))
                return (List<BorrowerProfile>)new XmlSerializer(typeof(List<BorrowerProfile>)).Deserialize(stream);
        }

        public void SaveAll(IList<BorrowerProfile> borrowers)
        {
            var tempPath = filePath + ".tmp";
            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                new XmlSerializer(typeof(List<BorrowerProfile>)).Serialize(stream, new List<BorrowerProfile>(borrowers));
            if (File.Exists(filePath)) File.Replace(tempPath, filePath, null);
            else File.Move(tempPath, filePath);
        }
    }
}
