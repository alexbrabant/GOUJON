using Logic;
using System.IO;
using System.Runtime.Serialization.Json;

namespace Storage
{
    public class JsonStorage : IStorage
    {
        private string fileName;
        public JsonStorage(string filename)
        {
            this.fileName = filename;
        }
        public Notebook Load()
        {
            Notebook nb = null;
            try
            {
                DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(Notebook));
                using (Stream stream = new FileStream(fileName, FileMode.Open))
                {
                    nb = ser.ReadObject(stream) as Notebook;
                }
            }
            catch
            {
                nb = new Notebook();
            }

            return nb;
        }

        public void Save(Notebook nb)
        {
            DataContractJsonSerializer ser = new DataContractJsonSerializer(typeof(Notebook));

            using (Stream stream = new FileStream(fileName, FileMode.Create))
            {
                ser.WriteObject(stream, nb);
            }

        }
    }
}
