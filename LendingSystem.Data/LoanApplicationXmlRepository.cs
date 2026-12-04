using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using LendingSystem.Core;

namespace LendingSystem.Data
{
    public sealed class LoanApplicationXmlRepository : ILoanApplicationRepository
    {
        private readonly string filePath;
        public LoanApplicationXmlRepository()
        {
            var folder = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "CashABayLendingSystem");
            Directory.CreateDirectory(folder); filePath = Path.Combine(folder, "loan-applications.xml");
        }
        public IList<LoanApplication> LoadAll()
        {
            if (!File.Exists(filePath)) return new List<LoanApplication>();
            using (var stream = File.OpenRead(filePath)) return (List<LoanApplication>)new XmlSerializer(typeof(List<LoanApplication>)).Deserialize(stream);
        }
        public void SaveAll(IList<LoanApplication> applications)
        {
            var temp = filePath + ".tmp";
            using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None)) new XmlSerializer(typeof(List<LoanApplication>)).Serialize(stream, new List<LoanApplication>(applications));
            if (File.Exists(filePath)) File.Replace(temp, filePath, null); else File.Move(temp, filePath);
        }
    }
}
