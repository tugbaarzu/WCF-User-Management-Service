using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace WcfService1
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single)]
    public class Service1 : IService1
    {
        List<Kullanici> kullanicilarim = new List<Kullanici>();
        public bool YeniKullanici(Kullanici value)
        {
            if (value.Kullad == "" || value.Sifre == "" || value.Isim == "" || value.Email == "" || value.Soyisim == "")
            {
                return false;
            }

            for (int i = 0; i < kullanicilarim.Count; i++)
            {
                if (kullanicilarim[i].Kullad == value.Kullad)
                {
                    return false;
                }
            }

            kullanicilarim.Add(value);
            return true;
        }

        public bool SifreKontrol(string kulad, string sifre)
        {
            for (int i = 0; i < kullanicilarim.Count; i++)
            {
                if (kullanicilarim[i].Kullad == kulad && kullanicilarim[i].Sifre == sifre)
                {
                    return true;
                }
            }
            return false;
        }

        public List<Kullanici> KulaniciListesi(string kulad, string sifre)
        {
            if (SifreKontrol(kulad, sifre) != true)
            {
                return new List<Kullanici>();
            }

            List<Kullanici> gidecek = new List<Kullanici>();

            for (int i = 0; i < kullanicilarim.Count; i++)
            {
                gidecek.Add(new Kullanici {Kullad = kullanicilarim[i].Kullad,Isim=kullanicilarim[i].Isim,Soyisim=kullanicilarim[i].Soyisim });
            }
            return gidecek;

        }

        public bool AktifEt(string kulad, string sifre, string kimi)
        {
            throw new NotImplementedException();
        }

        public bool AdminEt(string kulad, string sifre, string kimi)
        {
            throw new NotImplementedException();
        }

        public bool KulSil(string kulad, string sifre, string kimi)
        {
            throw new NotImplementedException();
        }
    }
}
