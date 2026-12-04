using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using LendingSystem.Core;
namespace LendingSystem.Data
{
    public sealed class LoanProductXmlRepository : ILoanProductRepository
    {
        private readonly string filePath;
        public LoanProductXmlRepository(){var dir=Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),"CashABayLendingSystem");Directory.CreateDirectory(dir);filePath=Path.Combine(dir,"loan-products.xml");}
        public IList<LoanProduct> LoadAll(){if(!File.Exists(filePath))return new List<LoanProduct>();using(var s=File.OpenRead(filePath))return (List<LoanProduct>)new XmlSerializer(typeof(List<LoanProduct>)).Deserialize(s);}
        public void SaveAll(IList<LoanProduct> products){var tmp=filePath+".tmp";using(var s=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None))new XmlSerializer(typeof(List<LoanProduct>)).Serialize(s,new List<LoanProduct>(products));if(File.Exists(filePath))File.Replace(tmp,filePath,null);else File.Move(tmp,filePath);}
    }
}
