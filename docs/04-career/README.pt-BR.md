| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. A carreira

## Uma regra nova por turno

| Turno | Regra nova | Outras novidades |
|---|---|---|
| 1. Primeiro dia | Tecnologia alienígena para a Terra é confiscada | |
| 2. Escrita criativa | O item deve ser o declarado | O relatório |
| 3. Intercâmbio cultural | Cultura violenta da Terra é confiscada | Naves saindo da Terra, mensagens humanas |
| 4. Peso na consciência | O peso deve bater | Incidentes |
| 5. Fundo falso | Contrabando escondido | O scanner |
| 6. Lacrado e assinado | O lacre deve bater | |
| 7. Incidente diplomático | Um porto sob embargo | |
| 8. De onde você vem? | O porto deve bater | |
| 9. Carga muito importante | Diplomatas são perdoados | |
| 10. A auditoria | Um item proibido | |

O turno N usa os N primeiros valores de `ProtocolRule`. A tela acompanha: o lacre só aparece no
manifesto no turno 6, quando passa a importar. Um iniciante nunca vê um campo e se pergunta se ele é
importante.

Veja três passos desse caminho:

- ▶ [Turno 1](../media/videos/video-20261224-212504.mp4): uma regra e só o item declarado para olhar.
- ▶ [Turno 2](../media/videos/video-20261224-212546.mp4): o manifesto pode mentir, e surge o relatório.
- ▶ [Turno 4](../media/videos/video-20261224-212904.mp4): o peso aparece no manifesto e na balança.

O turno 9 é a virada: depois de oito turnos aprendendo a dizer não, uma regra diz sim.

## O que passa de um turno para outro

Créditos, confiança e contaminação acompanham o jogador. Duas coisas suavizam isso:

- depois de cada turno a contaminação cai **pela metade**, e a confiança sobe para pelo menos **45**;
- um turno fracassado não muda **nada**. O jogador tenta de novo com os mesmos medidores.

Sem isso, um dia ruim pioraria o seguinte, e a carreira estaria perdida muito antes de o jogo avisar.

Uma nova tentativa usa outra seed (`Attempt` faz parte dela), então é um novo dia, não um teste de
memória.

## O save é pequeno

`career.json` guarda o **início** do próximo turno: seed, número do turno, tentativa, medidores,
melhorias e conceitos. Todo o resto é gerado de novo. Sair no meio de um turno só o faz recomeçar.

## Melhorias

| Melhoria | Preços | A partir do turno | Efeito por nível |
|---|---|---|---|
| Café mais forte | 60, 110 | 2 | +20 segundos |
| Advogado barato | 90, 150 | 2 | −1 na confiança perdida por carimbo errado |
| Balança inteligente | 120 | 4 | Pesos errados em vermelho |
| Bateria maior | 70, 120 | 5 | +25 de energia |
| Lente limpa | 80, 130 | 5 | −5 de energia por escaneamento |
| Lâmpada de lacres | 140 | 6 | Lacres errados em vermelho |

Tudo custa 1.070 créditos, um pouco mais do que rende uma carreira muito boa. O jogador precisa
escolher, e escolher é a parte divertida.

## Balanceamento por simulação

O `SimulatedOfficer` joga sem tela. Ele conhece todas as regras, mas deixa passar cada problema com
certa probabilidade, que é como as pessoas erram neste trabalho. Um regulamento maior é mais difícil
de lembrar, então ele erra 6% mais a cada regra extra.

Turnos concluídos, em 400 por célula, sem melhorias, começando com 60 de confiança e 15 de
contaminação:

| Turno | Fraco | Médio | Forte |
|---|---|---|---|
| 1 | 100% | 100% | 100% |
| 4 | 99,8% | 100% | 100% |
| 5 | 94,5% | 99,8% | 100% |
| 6 | 85,3% | 99,5% | 100% |
| 7 | 79,8% | 97,3% | 100% |
| 8 | 67,3% | 97,8% | 100% |
| 9 | 60,0% | 93,0% | 99,8% |
| 10 | 29,0% | 90,3% | 99,5% |

Em carreiras inteiras (200 por perfil, comprando melhorias), o oficial fraco joga 13,8 turnos para
terminar os dez, e os outros, cerca de 10. O final os separa: o melhor vai para 178 das 200 carreiras
fortes, 81 das 200 médias e nenhuma das fracas.

O turno 10 é um degrau alto para o oficial fraco de propósito: é a prova final.

Oficiais simulados não são pessoas. Eles dizem se a curva tem a forma certa, não se o jogo é
divertido. `BalanceTests` protege essa forma com limites largos: a curva desce, as punições
nunca ficam mais leves e, a partir do turno 6, a habilidade faz diferença visível. Também confere que uma estratégia
preguiçosa, aprovar tudo, para de funcionar até o turno 5.

## Os finais

| Confiança final | Contaminação final | Final |
|---|---|---|
| 80 ou mais | 20 ou menos | Oficial do éon |
| 50 ou mais | 50 ou menos | Estatísticas aceitáveis |
| qualquer outra coisa | | Simpatizante dos humanos |

Próximo: [5. Áudio](../05-audio/README.pt-BR.md)
