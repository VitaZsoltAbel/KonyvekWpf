# Könyvtár kezelése – WPF

## Megnyitás

Visual Studióban nyisd meg a `KonyvekWpf.csproj` fájlt, majd indítsd el az alkalmazást.
Windowsos .NET 8 SDK szükséges hozzá.

## Használat

- Induláskor a program betölti a `konyvek.json` fájlt.
- Válassz ki egy sort a könyv adatainak megjelenítéséhez és módosításához.
- A szerzőket és a kategóriákat pontosvesszővel válaszd el.
- A hozzáadás, módosítás és törlés után a program automatikusan elmenti a JSON-t.
- A „JSON újratöltése” gomb újra beolvassa a fájlt.

A program a futtatott alkalmazás mappájában lévő `konyvek.json` fájlt használja. Visual Studio indításkor ez általában a `bin\Debug\net8.0-windows` mappa. A projektben lévő JSON a build során oda másolódik.
