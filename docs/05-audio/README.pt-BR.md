| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Áudio

O jogo **não traz arquivos de áudio**. Sons e música são sintetizados quando ele inicia.

## Efeitos a partir de osciladores

`ToneGenerator.Generate` monta um som em quatro passos:

1. um **oscilador** produz uma onda cuja altura desliza de uma frequência inicial a uma final;
2. um **envelope** molda o volume: ataque de 4 ms (sem estalos) e queda linear;
3. as amostras são multiplicadas pela amplitude;
4. elas viram **PCM mono de 16 bits**, o formato que `SoundEffect` espera.

| Onda | Som | Usada em |
|---|---|---|
| Quadrada | Brilhante e áspera | Notificações, alarmes, "não é possível" |
| Triangular | Suave e redonda | Carimbos certos, scanner, mensagens, menus |
| Ruído | Valores aleatórios, cada um mantido por um ciclo | Atracação e carimbos |

| Efeito | Receita |
|---|---|
| `Dock` | 350 ms de ruído de 300 a 90 Hz: um casco contra a doca |
| `Stamp` | 120 ms de ruído de 260 a 60 Hz: uma pancada |
| `Correct` | Triangular subindo de 660 a 990 Hz |
| `Citation` | Quadrada caindo de 220 a 150 Hz: uma impressora mal-humorada |
| `Scan` | Triangular deslizando de 300 a 1100 Hz |
| `Alarm` | Quadrada subindo de 440 a 620 Hz |
| `Tick` | 50 ms a 740 Hz, uma vez por segundo nos últimos dez |

Um carimbo toca dois sons ao mesmo tempo: a pancada é a ação, o segundo é o veredito.

## A música

`Audio/Music/` descreve músicas como dados (`Song`, `Note`) e as renderiza com `SongRenderer`:
melodia, arpejo, baixo e um bumbo suave, depois um filtro passa-baixa e um pico seguro.

`MenuTheme` é um loop original de 16 compassos a **92 BPM em lá menor**, música de sala de espera
para uma estação espacial:

- **Acordes:** Am - F - C - G, com uma parte central mais calma, sem bateria.
- **Baixo:** notas curtas com silêncios entre elas. Ele anda na ponta dos pés.
- **Melodia:** só a escala pentatônica de lá menor (A C D E G), para nenhuma nota destoar, e nada
  acima de G5 (784 Hz), para nada ser estridente.

`MusicTests` conferem a escala, o limite de altura, a duração do loop e o pico. `MusicService` a toca
nos menus e a silencia aos poucos nos turnos, em que a leitura precisa de silêncio.

Voltar ao [README](../../README.pt-BR.md)
