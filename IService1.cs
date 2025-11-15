using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace WcfService1
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IService1
    {
       [OperationContract]
       bool YeniKullanici(Kullanici value);
        [OperationContract]
       bool SifreKontrol(string kulad, string sifre);
        [OperationContract]
        List<Kullanici> KulaniciListesi(string kulad, string sifre);
        [OperationContract]
        bool AktifEt(string kulad, string sifre, string kimi);
        [OperationContract]
        bool AdminEt(string kulad, string sifre, string kimi);
        [OperationContract]
        bool KulSil(string kulad, string sifre, string kimi);
    }


    [DataContract]
    public class Kullanici
    {
        string kulad;
        string sifre;
        string isim;
        string soyisim;
        string email;
        bool aktif = false;
        bool yonetici = false;

        [DataMember]
        public string Kullad
        {
            get { return kulad; }
            set { kulad = value; }
        }
        [DataMember]
        public string Sifre
        {
            get { return sifre; }
            set { sifre = value; }
        }
        [DataMember]
        public string Isim
        {
            get { return isim; }
            set { isim = value; }
        }
        [DataMember]
        public string Soyisim
        {
            get { return soyisim; }
            set { soyisim = value; }
        }
        [DataMember]
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        [DataMember]
        public bool Aktif
        {
            get { return aktif; }
            set { aktif = value; }
        }
        [DataMember]
        public bool Yonetici
        {
            get { return yonetici; }
            set { yonetici = value; }
        }

    } 
   
}
