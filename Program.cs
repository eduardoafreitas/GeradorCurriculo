using System;
using System.IO;
using System.Collections.Generic;

Console.WriteLine("=== GERADOR DE CURRÍCULO PROFISSIONAL ===");

Console.Write("Nome Completo: ");
string nome = Console.ReadLine() ?? "Nome não informado";

Console.Write("Cargo Pretendido: ");
string cargo = Console.ReadLine() ?? "Cargo não informado";

Console.Write("E-mail: ");
string email = Console.ReadLine() ?? "E-mail não informado";

// Definindo competências
List<string> competencias = new List<string>();
Console.WriteLine("\nDigite suas competências (ou 'fim' para encerrar):");

while (true)
{
    Console.Write("- ");
    string comp = Console.ReadLine() ?? "";
    if (comp.ToLower() == "fim") break;
    competencias.Add(comp);
}

// Montagem do Markdown
string markdown = $"""
# {nome}
## {cargo}

**Contato:** {email}

---

### Competências Técnicas
{string.Join("\n", competencias.Select(c => $"- {c}"))}

---
*Gerado automaticamente pelo meu App em C#*
""";

// salvar o arquivo markdown
string nomeArquivo = "curriculo_gerado.md";
File.WriteAllText(nomeArquivo, markdown);

Console.WriteLine($"\n✅ Sucesso! Seu currículo foi salvo em: {nomeArquivo}");