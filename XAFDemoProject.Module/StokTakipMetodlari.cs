using DevExpress.ExpressApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using XAFDemoProject.Module.BusinessObjects;
using static XAFDemoProject.Module.BusinessObjects.StokHareketleri;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Xpo.Metadata;
using System;
using DevExpress.Data.Filtering;
using static XAFDemoProject.Module.BusinessObjects.AnaDepoStokHareketleri;
using static XAFDemoProject.Module.BusinessObjects.Ana_Depo_Magaza_Transferleri;
using System.Security.Cryptography.Xml;

namespace XAFDemoProject.Module
{
    internal class StokTakipMetodlari
    {


        private Session session;
        public StokTakipMetodlari(Session session)
        {
            this.session = session;
        }

        public void StokDegisim(StokHareketleri Hareket, Urunler urun, Magazalar magaza)
        {

            CriteriaOperator criteria = new GroupOperator(GroupOperatorType.And,
            new BinaryOperator(nameof(MagazaUrunleri.Magaza), Hareket.Magaza),
            new BinaryOperator(nameof(MagazaUrunleri.Urun), Hareket.Urun));

            MagazaUrunleri magazaUrun = session.FindObject<MagazaUrunleri>(criteria);

            if (magazaUrun == null)
            {
                magazaUrun = new MagazaUrunleri(session)
                {
                    Magaza = Hareket.Magaza,
                    Urun = Hareket.Urun,
                    Stok = 0
                };

            }

            if (Hareket.GirisCikis == Islem.Iade)

            {
                magazaUrun.Stok += Hareket.Adet;
            }
            else if (Hareket.GirisCikis == Islem.Satıs|| Hareket.GirisCikis == Islem.File)
            {
                if (magazaUrun.Stok >= Hareket.Adet)
                {
                    magazaUrun.Stok -= Hareket.Adet;
                }
                else
                {
                    throw new UserFriendlyException($"çıkarılacak ürün sayısı ({Hareket.Adet}) stok sayısından ({magazaUrun.Stok}) fazla");
                }
            }


        }
        // ----------------------------------------------------------------------------------------------------------------------------------------------------------------------
        public void AnaDepoStokDegisim(AnaDepoStokHareketleri haraket, AnaDepo kayit)
        {
           int d=haraket.AnadepoStoklarıListesi.Count-1;

            if (haraket.Giriscikisyap == GirisCikis.Giris)
            {
                var b = haraket.AnadepoStoklarıListesi[d];




                    kayit.Stok += b.Adet;

                
            }


            else if (haraket.Giriscikisyap == GirisCikis.Cikis)
            {
               var c = haraket.AnadepoStoklarıListesi[d];
                

                    if (kayit.Stok >= c.Adet)
                    {
                        kayit.Stok -= c.Adet;
                    }
                    else
                    {
                        throw new UserFriendlyException($"çıkarılacak ürün sayısı ({c.Adet}) stok sayısından ({kayit.Stok}) fazla");
                    }

                
            }
        }
        //----------------------------------------------------------------------------
        public void AnaHaraket(AnaDepoStokHareketleri anaharaket)
        {


            List<AnaArkaPlan> IslemlerListesi = new List<AnaArkaPlan>(anaharaket.AnadepoStoklarıListesi); // Koleksiyonun kopyası
            int count = IslemlerListesi.Count;
            var b = IslemlerListesi[count - 1];
            List<AnaDepo> KayitlarListesi = new List<AnaDepo>();
            for (int i = 0; i < count; i++)
            {
                KayitlarListesi.Add(IslemlerListesi[i].KayitliUrunler);

            }


            var z = KayitlarListesi[KayitlarListesi.Count - 1];

            if (count > 1)
            {
                for (int i = 0; i < count - 1; i++)
                {
                    var a = IslemlerListesi[i];


                    var e = KayitlarListesi[i];

                    if (anaharaket.Giriscikisyap == GirisCikis.Giris || e.Stok > a.Adet)
                    {
                        AnaDepoStokHareketleri aa = new AnaDepoStokHareketleri(session)
                        {
                            Acıklama = anaharaket.Acıklama,
                            AnadepoStoklarıListesi = { a },
                            Giriscikisyap = anaharaket.Giriscikisyap,
                            Urun = e.Urun,
                            Tedarikci = anaharaket.Tedarikci,
                            Tarih = DateTime.Now,
                            Düzenleyen = anaharaket.Düzenleyen,
                            Adet = a.Adet
                        };


                        aa.Save();
                    }
                    else
                    {
                        throw new UserFriendlyException($"{e.Urun.Name} Ürünün stokları 0'ın altına inemez ");
                    }
                }
            }

            if (anaharaket.Giriscikisyap != GirisCikis.Giris && z.Stok < b.Adet)
            {
                throw new UserFriendlyException($"{z.Urun.Name} Ürünün stokları 0'ın altına inemez ");
            }

            anaharaket.Acıklama = anaharaket.Acıklama;
           
            anaharaket.Urun = z.Urun;
            anaharaket.Tarih = DateTime.Now;
            anaharaket.Adet = b.Adet;



        }
        //-----------------------------------------------------------------------------------------------------------------------------------------------------------------------


        public void Transfer(Ana_Depo_Magaza_Transferleri transfer)
        {
            List<AnaArkaPlan2> IslemlerListesi2 = new List<AnaArkaPlan2>(transfer.Kayitlar);
            int count = IslemlerListesi2.Count;
            var b = IslemlerListesi2[count - 1];
            List<MagazaUrunleri> magazaUruni = new List<MagazaUrunleri>(count);
            List<AnaDepo> AnaDepoKaydi = new List<AnaDepo>(count);



            for (int i = 0; i < count; i++)
            {
                CriteriaOperator criteria = new GroupOperator(GroupOperatorType.And,
                new BinaryOperator(nameof(MagazaUrunleri.Magaza), transfer.Magaza),
                new BinaryOperator(nameof(MagazaUrunleri.Urun), IslemlerListesi2[i].Urun));
                magazaUruni.Add(session.FindObject<MagazaUrunleri>(criteria));

                CriteriaOperator criteriaAnaDepo = new GroupOperator(GroupOperatorType.And,
                new BinaryOperator(nameof(AnaDepo.Urun), IslemlerListesi2[i].Urun));
                AnaDepoKaydi.Add(session.FindObject<AnaDepo>(criteriaAnaDepo));

                for (int a = 0; a < i; a++)
                {
                    if (IslemlerListesi2[i].Urun == IslemlerListesi2[a].Urun)
                    {
                        throw new UserFriendlyException($"{IslemlerListesi2[i].Urun.Name} ürünü için 2 defa işlem yapılamaz ");
                    }
                }
                if (IslemlerListesi2[i].Adet <= 0)
                {
                    throw new UserFriendlyException($"{IslemlerListesi2[i].Urun.Name} Ürünü için Geçerli bir adet değeri giriniz ! (adet>0 olmalı)");
                }


             


            }
            if (count > 1)
            {



                for (int i = 0; i < count - 1; i++)
                {



                    if (IslemlerListesi2[i] == null)
                    {

                    }
                    var a = IslemlerListesi2[i];

                    Ana_Depo_Magaza_Transferleri bb = new Ana_Depo_Magaza_Transferleri(session)
                    {
                        Magaza = transfer.Magaza,
                        MagazaUrunKaydi = magazaUruni[i],
                        AnadepoKaydi2 = AnaDepoKaydi[i],
                        Urun = IslemlerListesi2[i].Urun,
                        Adet = IslemlerListesi2[i].Adet,
                        TransferTuru = transfer.TransferTuru,
                        Kayitlar = { a },
                        Aciklama = transfer.Aciklama,
                        Tarih = DateTime.Now,


                    };
                }
            }

            transfer.Magaza = transfer.Magaza;
            transfer.MagazaUrunKaydi = magazaUruni[count - 1];
            transfer.AnadepoKaydi2 = AnaDepoKaydi[count - 1];
            transfer.Urun = IslemlerListesi2[count - 1].Urun;
            transfer.Adet = IslemlerListesi2[count - 1].Adet;
            
            
            transfer.Aciklama = transfer.Aciklama;
            transfer.Tarih = DateTime.Now;//          BURASI YAZILACAK
        }
        //----------------------------------------------------------------------------

        public void Transferler(Ana_Depo_Magaza_Transferleri transfer, AnaDepo AnaDepoKaydi, MagazaUrunleri magazaUruni)
        {
            int c = transfer.Kayitlar.Count;
            if(magazaUruni==null && AnaDepoKaydi==null)
            {
                throw new UserFriendlyException($"{magazaUruni.Urun.Name} ürünün Ana depoda ve {magazaUruni.Magaza.Name} mağazasında stoğu yok");
            }

            if (AnaDepoKaydi == null || magazaUruni == null)
            {
                if (AnaDepoKaydi == null && transfer.TransferTuru == TransferT.Mal_Gonderme)
                {
                    throw new UserFriendlyException($"Ana depoda {AnaDepoKaydi.Urun.Name} ürün yok");
                }
                else if (AnaDepoKaydi == null && magazaUruni != null)
                {
                    AnaDepo yeniukayit = new AnaDepo(session)
                    {
                        Urun = transfer.Kayitlar[c-1].Urun,
                        Stok = 0,

                    };
                    if (magazaUruni.Stok >= transfer.Adet)
                    {
                        magazaUruni.Stok -= transfer.Adet;
                        yeniukayit.Stok += transfer.Adet;
                    }
                    else
                    {

                        throw new UserFriendlyException($"Magazadaki {magazaUruni.Urun.Name} ürünün stok sayısı ( {magazaUruni.Stok} ) istenilen transfer işlemi için ( {transfer.Adet} ) yetersiz ! ");



                    }
                }
                    if (magazaUruni == null && transfer.TransferTuru == TransferT.Mal_Alımı)
                    {
                        throw new UserFriendlyException($"{magazaUruni.Urun.Name} ürünü {magazaUruni.Magaza} da bulunamadı");
                    }
                    else if (magazaUruni == null && AnaDepoKaydi != null)
                    {

                        MagazaUrunleri aa = new MagazaUrunleri(session)
                        {
                            Magaza = transfer.Magaza,
                            Urun = transfer.Kayitlar[c-1].Urun,
                            Stok = 0,
                        };

                        if (AnaDepoKaydi.Stok >= transfer.Adet)
                        {
                            AnaDepoKaydi.Stok -= transfer.Adet;
                            aa.Stok += transfer.Adet;
                        }
                        else
                        {
                            throw new UserFriendlyException($"Ana Depodaki {AnaDepoKaydi.Urun.Name} ürünün stok sayısı ( {AnaDepoKaydi.Stok} ) istenilen transfer işlemi için ( {transfer.Adet} ) yetersiz ! ");
                        }


                    }
                
            }
            else
            {

                if (transfer.TransferTuru == TransferT.Mal_Gonderme)
                {
                    if (AnaDepoKaydi.Stok >= transfer.Adet)
                    {
                        AnaDepoKaydi.Stok -= transfer.Adet;
                        magazaUruni.Stok += transfer.Adet;
                    }
                    else
                    {
                        throw new UserFriendlyException($"Ana Depodaki {AnaDepoKaydi.Urun.Name} ürünün stok sayısı ( {AnaDepoKaydi.Stok} ) istenilen transfer işlemi için ( {transfer.Adet} ) yetersiz ! ");
                    }
                }
                if (transfer.TransferTuru == TransferT.Mal_Alımı)
                {
                    if (magazaUruni.Stok >= transfer.Adet)
                    {
                        magazaUruni.Stok -= transfer.Adet;
                        AnaDepoKaydi.Stok += transfer.Adet;
                    }
                    else
                    {

                        throw new UserFriendlyException($"Magazadaki {magazaUruni.Urun.Name} ürünün stok sayısı ( {magazaUruni.Stok} ) istenilen transfer işlemi için ( {transfer.Adet} ) yetersiz ! ")
                        {

                        };
                    }
                }
            }

            
        }
    }
}