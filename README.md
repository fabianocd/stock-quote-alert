# stock-quote-alert

![CI](https://github.com/fabianocd/stock-quote-alert/actions/workflows/ci.yml/badge.svg)

Programa de console em C# (.NET 10) que monitora a cotação de um ativo da B3 e envia um e-mail aconselhando **venda** quando o preço sobe acima de uma referência, ou **compra** quando cai abaixo de outra.

```
stock-quote-alert.exe PETR4 22.67 22.59
                      │     │     └─ referência de COMPRA
                      │     └─ referência de VENDA
                      └─ ativo
```

## Como funciona

A cada `IntervalSeconds` segundos (60 por padrão), o programa consulta a cotação na [brapi](https://brapi.dev), compara com as duas referências e decide se envia o e-mail.

| Preço consultado         | Zona        | O que acontece                         |
|--------------------------|-------------|----------------------------------------|
| maior que a venda        | `AboveSell` | e-mail "PETR4: aconselho VENDER"       |
| menor que a compra       | `BelowBuy`  | e-mail "PETR4: aconselho COMPRAR"      |
| entre os dois (inclusive)| `Inside`    | só imprime o preço no console          |

- **Comparação estrita:** o enunciado diz "maior que" e "menor que", então um preço **igual** a uma referência conta como dentro da faixa.
- **Um e-mail por saída da faixa:** o e-mail só sai quando a zona **muda** para fora da faixa (veja [Anti-spam](#anti-spam-alerta-só-na-mudança-de-zona)). Se o preço continuar acima da venda nas consultas seguintes, nenhum e-mail novo é enviado. Quando o preço volta para a faixa, o alerta "rearma".
- **Salto direto:** se o preço for de acima da venda direto para abaixo da compra (sem passar pela faixa), o e-mail de compra é enviado.
- **Zona inicial = dentro da faixa:** se o programa já começar com o preço fora da faixa, a primeira consulta dispara o e-mail.

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Um token da brapi (gratuito, em [brapi.dev/dashboard](https://brapi.dev/dashboard))
- Uma conta de e-mail com acesso SMTP. Para o Gmail, é preciso uma **senha de app** (veja abaixo).

## Configuração

As configurações ficam em `appsettings.json`, que **não é versionado** (está no `.gitignore`, porque guarda senha e token). O repositório traz um modelo:

```bash
cp src/StockQuoteAlert/appsettings.example.json src/StockQuoteAlert/appsettings.json
```

Depois, preencha os valores:

| Campo                      | Descrição                                               | Exemplo                |
|----------------------------|---------------------------------------------------------|------------------------|
| `Smtp.Host`                | servidor SMTP                                           | `smtp.gmail.com`       |
| `Smtp.Port`                | porta SMTP (1–65535; padrão 587)                        | `587`                  |
| `Smtp.Username`            | usuário da conta de e-mail                              | `seu-email@gmail.com`  |
| `Smtp.Password`            | senha (no Gmail, a senha de app)                        | `abcdefghijklmnop`     |
| `Email.From`               | remetente (mesma conta do `Username`)                   | `seu-email@gmail.com`  |
| `Email.To`                 | destinatário dos alertas (qualquer endereço)            | `destino@exemplo.com`  |
| `Brapi.Token`              | token da brapi                                          | `...`                  |
| `Monitor.IntervalSeconds`  | intervalo entre consultas, em segundos (mínimo 10; padrão 60) | `60`             |

A configuração é **validada na inicialização**: se algo estiver errado, o programa lista **todos** os problemas de uma vez e encerra com código 1, antes de fazer qualquer consulta. Uma chave com erro de digitação (por exemplo, `"IntervalSecond"`) também é rejeitada, em vez de ser ignorada em silêncio.

```
Erro: o appsettings.json tem problemas:
  - Smtp.Password é obrigatório.
  - Brapi.Token é obrigatório.
```

### Senha de app do Gmail

1. Ative a verificação em duas etapas na conta Google.
2. Acesse [myaccount.google.com/apppasswords](https://myaccount.google.com/apppasswords) e crie uma senha de app.
3. Use as 16 letras geradas (sem espaços) em `Smtp.Password`.

A senha normal da conta **não funciona** no SMTP do Gmail.

### Cota da brapi e intervalo

Cada consulta conta como uma requisição na cota mensal da brapi. No plano gratuito, a central de ajuda informa **15.000 requisições por mês** e cotações com **atraso de cerca de 30 minutos** (confira os valores vigentes em [brapi.dev/pricing](https://brapi.dev/pricing)).

| Intervalo | Uso                                  | Requisições/dia | Requisições/mês |
|-----------|--------------------------------------|-----------------|-----------------|
| 60 s      | só no pregão (7 h, 21 dias úteis)    | 420             | 8.820           |
| 60 s      | 24 h por dia (30 dias)               | 1.440           | 43.200          |
| 180 s     | 24 h por dia (30 dias)               | 480             | 14.400          |
| 300 s     | 24 h por dia (30 dias)               | 288             | 8.640           |

O padrão de 60 s cabe na cota gratuita quando o programa roda durante o pregão. Para deixá-lo ligado 24 h por dia no plano gratuito, use `IntervalSeconds` de **180 ou mais**. Como a cotação gratuita já vem atrasada, consultar com mais frequência não traz um preço mais novo. O mínimo de 10 s existe para que um valor muito baixo não esgote a cota em poucas horas (com 10 s, seriam 8.640 requisições por dia).

## Como executar

Com o `dotnet run`:

```bash
dotnet run --project src/StockQuoteAlert -- PETR4 22.67 22.59
```

Ou gerando o executável (um único arquivo, que precisa do runtime do .NET 10 instalado):

```bash
dotnet publish src/StockQuoteAlert -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o publish
publish\stock-quote-alert.exe PETR4 22.67 22.59
```

O `appsettings.json` é copiado para a pasta `publish` ao lado do executável, e o programa sempre o procura na pasta do executável (não na pasta de onde ele é chamado). Para um executável que roda sem o .NET instalado, use `--self-contained true`.

Os preços usam **ponto** como separador decimal (`22.67`), independente do idioma do sistema.

Exemplo de saída:

```
Monitorando PETR4 a cada 60 s (venda acima de 22,67, compra abaixo de 22,59). Ctrl+C para sair.
[14:02:10] PETR4: 22,61
[14:03:10] PETR4: 22,70
[14:03:11] E-mail de alerta enviado (AboveSell).
[14:04:11] PETR4: 22,72
```

- **Ctrl+C** encerra o programa de forma controlada: ele imprime `Monitoramento encerrado.` e sai com código 0.
- Argumentos ou configuração inválidos: mensagem de erro + código de saída 1.
- **Uma falha numa consulta ou no envio do e-mail não derruba o programa:** o erro é impresso e a próxima tentativa acontece depois do intervalo normal (sem martelar a API).

## Testes

```bash
dotnet test
```

São 31 testes (xUnit), que cobrem:

- **Regra de alerta** (`AlertEvaluator`): dentro, acima e abaixo da faixa; preço igual à referência; repetição sem novo alerta; volta para a faixa e novo cruzamento; salto direto da venda para a compra.
- **Argumentos** (`AlertArguments`): caminho feliz, ticker em minúsculas ou com espaços, preço inteiro, quantidade errada de argumentos, número inválido (inclusive `22,67` e `R$22.67`), venda menor ou igual à compra.
- **Configuração** (`AppSettings.Validate`): campos vazios, porta fora do intervalo, e-mail inválido, intervalo abaixo do mínimo e vários erros juntos.

O GitHub Actions roda o build e os testes a cada push e pull request na `main` (badge no topo).

## Arquitetura

```
src/StockQuoteAlert/
├─ Program.cs                  lê os argumentos e a config, monta as classes e trata o Ctrl+C
├─ Cli/AlertArguments.cs       parse e validação dos 3 argumentos
├─ Configuration/              AppSettings (Load + Validate) e uma classe por seção do JSON
├─ Domain/                     PriceZone, AlertDecision e AlertEvaluator (a regra de alerta)
├─ Quotes/                     QuoteProvider (interface) e BrapiQuoteProvider
├─ Notifications/              AlertNotifier (interface) e EmailAlertNotifier (MailKit)
└─ Monitoring/QuoteLoop.cs     o loop: consulta → avalia → notifica → espera
tests/StockQuoteAlert.Tests/   testes xUnit
```

A regra de alerta (`Domain/`) não depende de rede, e-mail nem relógio: recebe um preço e devolve a decisão. Por isso, ela é testada sem internet. A cotação e o e-mail ficam atrás de interfaces (`QuoteProvider` e `AlertNotifier`), então trocar a brapi por outra API, ou o e-mail por outro canal, não mexe no loop nem na regra. O `Program.cs` é o único lugar que cria as classes concretas e liga tudo.

## Decisões e diferenciais

### Anti-spam: alerta só na mudança de zona

Sem esse controle, um preço que fica acima da venda por 1 hora, consultado a cada 60 s, geraria 60 e-mails iguais. O `AlertEvaluator` guarda a zona atual (`Inside`, `AboveSell` ou `BelowBuy`) e só alerta quando a nova zona está fora da faixa **e** é diferente da anterior.

### Testes automatizados

As partes que decidem o comportamento do programa (a regra de alerta, os argumentos e a configuração) têm 31 testes, que rodam em segundos e sem rede (veja [Testes](#testes)). As partes que dependem de rede (a consulta e o envio do e-mail) foram testadas manualmente.

### CI com GitHub Actions

A cada push, o GitHub Actions compila o projeto e roda os testes numa máquina limpa. Isso garante que o projeto funciona fora do meu computador, sem o meu `appsettings.json` e sem nada instalado antes.

### Outras escolhas

- **`decimal` para preços** e parse com `InvariantCulture`: `22.67` é sempre lido igual, em qualquer idioma do sistema. O texto `22,67` é rejeitado com uma mensagem clara, em vez de virar `2267`.
- **Validação completa na inicialização:** argumentos e configuração são conferidos antes da primeira consulta, com todos os erros listados de uma vez.
- **Um único `HttpClient`**, criado uma vez, com timeout de 10 s e o token no header `Authorization: Bearer` (não aparece na URL).
- **MailKit** em vez do `System.Net.Mail.SmtpClient`, que a Microsoft não recomenda para projetos novos.
- **Segredos fora do git:** só o `appsettings.example.json` é versionado.

## Limitações conhecidas

- **Preço oscilando em cima da linha:** se o preço cruzar a referência várias vezes (22,66 → 22,68 → 22,66 → 22,68), sai um e-mail a cada cruzamento.
- **Reiniciar o programa zera a zona:** se o preço ainda estiver fora da faixa, o e-mail é enviado de novo.
- **Fora do horário do pregão** o programa continua consultando, e gasta cota com o mesmo preço.
- Os casos de ticker vazio e preço não positivo são validados no código, mas não têm teste automatizado.
- O `QuoteLoop`, o `BrapiQuoteProvider` e o `EmailAlertNotifier` não têm testes automatizados (dependem de rede); foram testados manualmente.

## Melhorias futuras

- **Cooldown** (tempo mínimo entre dois e-mails), para resolver a oscilação em cima da linha.
- **Pausa fora do horário do pregão**, para economizar a cota.
- **Testes do `QuoteLoop`** com implementações falsas de `QuoteProvider` e `AlertNotifier`.
- E-mail em HTML.

## Solução de problemas

| Mensagem | Causa provável |
|---|---|
| `arquivo de configuração não encontrado` | o `appsettings.json` não foi criado a partir do example, ou não está na pasta do executável |
| `A brapi respondeu 401` | `Brapi.Token` vazio ou inválido |
| `A brapi respondeu 404` | ticker inexistente (confira o código do ativo) |
| `The SMTP server has unexpectedly disconnected` | credencial recusada pelo Gmail: use a **senha de app**, e confira se `Smtp.Host`, `Username` e `From` são da mesma conta |
| `Este host não é conhecido` | `Smtp.Host` errado ou sem internet |

## Uso de IA

Usei o **Claude Code** (Anthropic) ao longo do projeto, como um mentor. Minha linguagem principal é Python, e C# e mercado financeiro eram novos para mim.

**Como a IA foi usada:**

- **Explicações:** antes de cada passo (planejados antes de começar o projeto) pedi para ela me explicar o que eu precisava saber para fazê-lo (para focar no que eu precisava aprender, com o tempo que eu tinha para o case), indicando tópicos importantes e as suas sintaxes, usando paralelos com Python e Java (linguagens que domino melhor). Assim, fui aprendendo a sintaxe ao longo do projeto.
- **Partes técnicas:** ajuda em partes mais específicas, como bibliotecas (MailKit), configuração de testes, funcionamento e tratamento de loop, partes mais sensíveis do código.
- **Integrações:** apoio na chamada da API e em partes relacionadas ao SMTP.
- **Este README** foi escrito pelo Claude a partir das minhas decisões e anotações, e revisado por mim.
