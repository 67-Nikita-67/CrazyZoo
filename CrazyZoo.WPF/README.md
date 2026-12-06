Crazy Zoo

Projekti kirjeldus
Crazy Zoo on C# ja WPF abil loodud rakendus, kus kasutaja saab erinevate loomadega tegevusi teha.
Rakenduses on neli looma:

*Monkey – ahv
*Penguin – pingviin
*Lion – lõvi
*Parrot – papagoi

Igal looma on nimi, energia, õnnelikkus ja oma CrazyAction.
Projekti struktuur

*CrazyZoo.Core – klassid, liidesed ja programmi loogika.
*CrazyZoo.WPF – graafiline kasutajaliides.

Klassid ja liidesed
Animal on abstraktne baasklass.
Alamklassid: Monkey, Penguin, Lion, Parrot.

Liidesed:

*ISwimmable – ujumine
*IClimb – ronimine
*Ifly – lendamine
*ITalk – rääkimine

CrazyAction

*Monkey korraldab banaanipeo.
*Penguin alustab jäätantsu.
*Lion teeb väga valju möirge.
*Parrot jäljendab loomaaia töötajat.
*CrazyAction muudab looma energiat ja õnnelikkust.

WPF kasutajaliides
Rakenduses kasutatakse ObservableCollection, DataTemplate, ProgressBar, Expander ja TabControl elemente.
ProgressBar võimaldab jälgida looma energiat ja õnnelikkust.

Testimine

*Ahvi ronimisel väheneb energia 15 võrra.
*Pingviin ei saa lennata.
*Lõvi CrazyAction vähendab energiat 25 võrra.
*Papagoi lendamisel väheneb energia 20 võrra.
*Papagoi rääkimisel väheneb energia 5 võrra.
*Tühja nimega looma ei saa lisada.
*Kui energiat ei ole piisavalt, tegevust ei toimu.

Käivitamine

1.Ava CrazyZoo.sln Visual Studios.
2.Vali käivitusprojektiks CrazyZoo.WPF.
3.Vajuta F5.

GitHub koostöö

Issue: [Lisa link]
Pull Request: [Lisa link]
Code Review: [Lisa kirjeldus]

AI kasutmine
Kasutasin ChatGPT-d C# ja WPF mõistete selgitamiseks ning näidiskoodi koostamiseks. Kontrollisin koodi ja tegin vajalikud parandused.



## CrazyZoo Vol.5 – EF Core, SOLID ja DDD
### Entity Framework Core

Selles versioonis lisasin oma projektile Entity Framework Core'i. Nüüd saab andmeid salvestada ja laadida ka EF Core'i abil.
Lisasin järgmised klassid:

- `ZooDbContext`
- `ZooDbContextFactory`
- `EfWorldStorage`

Programmi käivitamisel saab valida EF Core'i või ADO.NET-i vahel. JSON ja XML töötavad samuti edasi.

### Päriluse kaardistus

Kasutasin TPH (Table Per Hierarchy) meetodit. Kõik loomad salvestatakse ühte tabelisse `Animals`. Veerg `Type` näitab, mis tüüpi loomaga on tegemist.
Salvestan looma ID, nime, tüübi, energia, õnnelikkuse ja rühma. Kõik andmed salvestatakse ühe tehinguga.

### SOLID

Kasutasin SRP (Single Responsibility Principle) printsiipi.
Alguses toimus andmete salvestamine ja objektide teisendamine ühes klassis. Hiljem tegin eraldi klassi `AnimalMapper`.
Nüüd tegeleb `EfWorldStorage` andmete salvestamise ja laadimisega ning `AnimalMapper` objektide teisendamisega. Nii on kood lihtsam ja arusaadavam.

### DDD

Minu projektis:

- **Entity** – `Animal`, sest igal loomal on oma ID.
- **Value Object** – `AnimalName`, mis kontrollib looma nime.
- **Aggregate** – loomarühm. Agregaadi piiriks valisin ühte rühma kuuluvad loomad.
- **Domain Rule** – looma energia ja õnnelikkus peavad olema vahemikus 0–100. Kui loomal ei ole piisavalt energiat, siis ta ei saa tegevust teha.

Need reeglid asuvad mudelis, mitte ViewModelis.

### Andmebaasi seadistamine

Alguses oli mul probleem LocalDB-ga, aga sain selle korda.
Andmebaasi kasutamiseks on vaja:

1. Paigaldada SQL Server Express LocalDB.
2. Käivitada CMD-s käsk:
`sqllocaldb start MSSQLLocalDB`

3. Avada Visual Studios Package Manager Console.
4. Käivitada käsk:
`Update-Database -Project CrazyZoo.core -StartupProject CrazyZoo.WPF -Context ZooDbContext`

5. Käivitada programm ja valida EF Core.
6. Valida Storage → Database.

Andmete salvestamiseks kasutan nuppu Save World ja laadimiseks Load World.