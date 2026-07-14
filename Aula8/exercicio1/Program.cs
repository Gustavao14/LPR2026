using System;
 
public struct filme
{
    public string titulo;
    public string diretor;
    public int anolancamento;
    public int duracaominutos;
    }
    class cinema9{
      static void Main() {
     filme[]filmesDS = new filme[3];
  filmesDS[1] = new filme { titulo = "Casablanca", diretor = "Michael Curtiz", anolancamento = 1942, duracaominutos = 102};
  filmesDS[2] = new filme { titulo = "Citizen Kane - O mundo ao seus pés", diretor = "Orson Welles", anolancamento = 1941, duracaominutos = 119};
  filmesDS[3] = new filme { titulo = "Psico", diretor = "Alfred Hitchcock", anolancamento = 1960, duracaominutos = 109};
    filme maisantigo = filmesDS[0];
    for (int i = 0; i<filmesDS.Length; i++){
   if (filmesDS[i].anolancamento < maisantigo.anolancamento)
  {
   maisantigo = filmesDS[i];  
  }
    }

        Console.WriteLine($"Título: {maisantigo.titulo}");
        Console.WriteLine($"Diretor: {maisantigo.diretor}");
        Console.WriteLine($"Ano de lançamento: {maisantigo.anolancamento}");
      }
    }
    