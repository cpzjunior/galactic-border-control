| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Como contribuir

Contribuições ao Galactic Border Control são bem-vindas. O código existe para ser lido tanto quanto
jogado, então código mais claro e documentação melhor valem tanto quanto recursos novos.

## Issues

Para um bug, informe quando possível:

* Versão do jogo (no menu principal) e sistema operacional
* O turno da carreira, ou as opções do plantão livre e a seed (na tela de resultado)
* O que aconteceu e o que você esperava

Para uma ideia, explique como ela muda a forma de jogar. Abra uma issue antes de mudanças grandes.

## Pull requests

* Mantenha o foco e explique o que mudou e por quê.
* Rode `dotnet build` e `dotnet test`. Avisos são erros.
* Jogue a mudança pelo menos uma vez: testes não mostram se algo é divertido.

## Código

* Mantenha `Core/` sem MonoGame.
* Mantenha toda regra de inspeção em `Core/Protocol.cs` (`Inspector`), coberta por testes.
* Comunique-se por eventos (`EventBus`) em vez de chamadas diretas entre sistemas.
* Documente todo membro público com `/// <summary>` e escreva todo `using` explicitamente.
* Escreva comentários em inglês e explique o porquê, não só o quê.
* Baseie mudanças de balanceamento em turnos simulados
  ([como](docs/03-how-to/README.pt-BR.md#ajustar-a-dificuldade)).

## Textos e traduções

* Um texto novo precisa da chave em todos os arquivos de `src/GalacticBorderControl/Content/Lang/`.
* Use só caracteres Latin-1 e textos curtos: papéis e botões têm tamanho fixo.
* A sátira é sobre a burocracia e a humanidade em geral. Deixe de fora países, religiões, partidos e
  pessoas reais.
* A documentação existe em inglês, português do Brasil e no formato `.ai.md`. Se não puder traduzir
  uma mudança, avise no pull request.

## Recursos

A arte são formas primitivas, e o som é sintetizado. Não adicione imagens, sons ou fontes sem o
direito de compartilhá-los.

## Licença

Ao contribuir, você concorda que suas contribuições sejam distribuídas sob a [Licença MIT](LICENSE).
