using Microsoft.EntityFrameworkCore;
using OBS_App.Data;
using OBS_App.Models;

namespace OBS_App.Infrastructure;

public static class ObsDemoDataSeed
{
    public static async Task SeedAsync(IdentityDataContext context)
    {
        if (await context.Ogrenciler.AnyAsync(o => o.OgrenciEposta == DemoSeedConstants.OgrenciEmail)
            && await context.Ogretmenler.AnyAsync(o => o.OgretmenEposta == DemoSeedConstants.OgretmenEmail))
            return;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var fakulte = await context.Fakulteler.FirstOrDefaultAsync(f => f.FakulteAd == DemoSeedConstants.FakulteAd);
        if (fakulte == null)
        {
            fakulte = new Fakulte
            {
                FakulteAd = DemoSeedConstants.FakulteAd,
                FakulteOgretmenSayisi = 0,
                FakulteOgrenciSayisi = 0,
                FakulteDersSayisi = 0,
                OlusturmaTarihi = today
            };
            context.Fakulteler.Add(fakulte);
            await context.SaveChangesAsync();
        }

        var bolum = await context.Bolumler.FirstOrDefaultAsync(b =>
            b.BolumAd == DemoSeedConstants.BolumAd && b.FakulteId == fakulte.Id);
        if (bolum == null)
        {
            bolum = new Bolum
            {
                BolumAd = DemoSeedConstants.BolumAd,
                BolumBaskani = null,
                FakulteId = fakulte.Id
            };
            context.Bolumler.Add(bolum);
            await context.SaveChangesAsync();
        }

        var ogretmen = await context.Ogretmenler.FirstOrDefaultAsync(o =>
            o.OgretmenEposta == DemoSeedConstants.OgretmenEmail);
        if (ogretmen == null)
        {
            var adresOgretmen = new Adres
            {
                Ulke = "Türkiye",
                Sehir = "İstanbul",
                Ilce = "Kadıköy",
                AcıkAdres = "Demo öğretmen adresi"
            };
            context.Adresler.Add(adresOgretmen);
            await context.SaveChangesAsync();

            ogretmen = new Ogretmens
            {
                OgretmenAd = "Demo",
                OgretmenSoyad = "Öğretmen",
                OgretmenUnvan = "Dr. Öğretim Üyesi",
                OgretmenEposta = DemoSeedConstants.OgretmenEmail,
                OgretmenParola = DemoSeedConstants.DemoSharedPassword,
                OgretmenParolaOnayla = DemoSeedConstants.DemoSharedPassword,
                OgretmenOfis = "A-101",
                OgretmenGorusme = "Çarşamba 14:00-16:00",
                OgretmenTelefon = "05551234567",
                OgretmenCinsiyet = "Belirtilmedi",
                OgretmenDogumTarihi = new DateOnly(1980, 1, 15),
                OgretmenBaslamaTarihi = new DateOnly(2015, 9, 1),
                OgretmenFotograf = null,
                AdresId = adresOgretmen.Id,
                Adres = adresOgretmen,
                BolumId = bolum.Id,
                FakulteId = fakulte.Id,
                Fakulte = fakulte
            };
            context.Ogretmenler.Add(ogretmen);
            await context.SaveChangesAsync();
        }

        var ders = await context.Dersler.FirstOrDefaultAsync(d =>
            d.DersKod == DemoSeedConstants.DersKod && d.BolumId == bolum.Id);
        if (ders == null)
        {
            ders = new Ders
            {
                DersAd = "Programlamaya Giriş",
                DersKod = DemoSeedConstants.DersKod,
                DersKredi = "3",
                DersGün = "Pazartesi",
                DersSaat = "09:00-11:00",
                DersAkts = "5",
                OlusturmaTarihi = today,
                BolumId = bolum.Id,
                OgretmensId = ogretmen.Id,
                Fakulte = fakulte
            };
            context.Dersler.Add(ders);
            await context.SaveChangesAsync();
        }
        else if (ders.OgretmensId != ogretmen.Id)
        {
            ders.OgretmensId = ogretmen.Id;
            context.Dersler.Update(ders);
            await context.SaveChangesAsync();
        }

        var ogrenci = await context.Ogrenciler.FirstOrDefaultAsync(o =>
            o.OgrenciEposta == DemoSeedConstants.OgrenciEmail);
        if (ogrenci == null)
        {
            var adresOgrenci = new Adres
            {
                Ulke = "Türkiye",
                Sehir = "İstanbul",
                Ilce = "Üsküdar",
                AcıkAdres = "Demo öğrenci adresi"
            };
            context.Adresler.Add(adresOgrenci);
            await context.SaveChangesAsync();

            var ogrenciDanisman = ogretmen.OgretmenAd + " " + ogretmen.OgretmenSoyad;
            ogrenci = new Ogrencis
            {
                OgrenciTc = "12345678901",
                OgrenciAd = "Demo",
                OgrenciSoyad = "Öğrenci",
                OgrenciEposta = DemoSeedConstants.OgrenciEmail,
                OgrenciCinsiyet = "Belirtilmedi",
                OgrenciSinif = 1,
                OgrenciTelefon = "05559876543",
                OgrenciParola = DemoSeedConstants.DemoSharedPassword,
                OgrenciParolaOnayla = DemoSeedConstants.DemoSharedPassword,
                OgrenciFotograf = null,
                OgrenciDanisman = ogrenciDanisman,
                OgrenciKayitTarihi = today,
                OgrenciDogumTarihi = new DateOnly(2003, 5, 20),
                AdresId = adresOgrenci.Id,
                Adres = adresOgrenci,
                BolumId = bolum.Id,
                FakulteId = fakulte.Id,
                Fakulte = fakulte
            };
            context.Ogrenciler.Add(ogrenci);
            await context.SaveChangesAsync();
        }

        ders = await context.Dersler.FirstOrDefaultAsync(d =>
            d.DersKod == DemoSeedConstants.DersKod && d.BolumId == bolum.Id);
        if (ders != null && ogrenci != null)
        {
            await context.Entry(ders).Collection(x => x.Ogrencisler).LoadAsync();
            if (ders.Ogrencisler.All(o => o.Id != ogrenci.Id))
            {
                ders.Ogrencisler.Add(ogrenci);
                await context.SaveChangesAsync();
            }
        }

        fakulte.FakulteOgretmenSayisi = await context.Ogretmenler.CountAsync(o => o.FakulteId == fakulte.Id);
        fakulte.FakulteOgrenciSayisi = await context.Ogrenciler.CountAsync(o => o.FakulteId == fakulte.Id);
        fakulte.FakulteDersSayisi = await context.Dersler.CountAsync(d => d.BolumId == bolum.Id);
        context.Fakulteler.Update(fakulte);
        await context.SaveChangesAsync();
    }
}
