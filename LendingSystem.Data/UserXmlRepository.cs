using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using LendingSystem.Core;

namespace LendingSystem.Data
{
    public sealed class UserXmlRepository : IUserRepository
    {
        private readonly string filePath;

        public UserXmlRepository()
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CashABayLendingSystem");
            Directory.CreateDirectory(folder);
            filePath = Path.Combine(folder, "users.xml");
        }

        public IList<UserAccount> LoadAll()
        {
            if (!File.Exists(filePath)) return new List<UserAccount>();
            using (var stream = File.OpenRead(filePath))
                return (List<UserAccount>)new XmlSerializer(typeof(List<UserAccount>)).Deserialize(stream);
        }

        public void SaveAll(IList<UserAccount> users)
        {
            var tempPath = filePath + ".tmp";
            using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                new XmlSerializer(typeof(List<UserAccount>)).Serialize(stream, new List<UserAccount>(users));
            if (File.Exists(filePath)) File.Replace(tempPath, filePath, null);
            else File.Move(tempPath, filePath);
        }
    }
}
