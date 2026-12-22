# AMPARO

> Nenhuma mulher precisa enfrentar a violência sozinha.

- Hackathon de Natal — Papo de Dev RJ · 2026
- Tema: Segurança Pública
- Participante: Caetano
- Área de atuação: desenvolvimento full stack
- Formato: aplicação web
- Apresentação: [descrição completa com prints](docs/apresentacao.md)
- Perfil para divulgação em caso de premiação: [GitHub @J-Caeta](https://github.com/J-Caeta)

## Sobre o projeto

O AMPARO é um protótipo independente que organiza informações verificáveis sobre serviços institucionais de apoio a mulheres, com o Rio de Janeiro como cidade-piloto. A proposta é facilitar a descoberta de alternativas por município e tipo de apoio, sem pedir relatos pessoais.

O AMPARO não é um serviço de emergência nem realiza atendimento, denúncias, encaminhamentos, candidaturas ou contato com instituições. Em perigo imediato, procure a Polícia Militar pelo 190. Para orientação e denúncias, consulte o Ligue 180. Confirme diretamente com cada instituição o funcionamento e a disponibilidade.

## Acesso à entrega

- Aplicação publicada na HostGator: [amparo.dev.br](https://amparo.dev.br/)
- Endereço provisório: [amparo.143-95-2-226.sslip.io](https://amparo.143-95-2-226.sslip.io/)
- Código-fonte: este repositório

## Versão entregue

Commit da versão entregue: [`0840f1c`](https://github.com/Caeta-Dev/AMPARO/commit/0840f1c56c02198c3644a9a27e459fcd9e7a36c4). Esse commit corresponde à aplicação e aos materiais apresentados. Após o envio, preservar essa versão e manter o repositório acessível à organização até 25/12/2026.

## Funcionalidades e resultados

- Canais oficiais 190 e 180.
- Catálogo público com cinco serviços institucionais do Rio de Janeiro, fontes e limitações registradas.
- Busca por município e categorias fechadas, com motor de cobertura que apresenta combinações e lacunas do catálogo.
- Mapa opcional e lista textual de instituições. Somente o NUDEM tem coordenada validada; o ponto representa o endereço, não a entrada do edifício.
- Amparo Recomeço: oportunidades públicas com prazo, público, requisitos, fonte e data de revisão. Registros vencidos ou sem revisão recente são ocultados; inscrições ocorrem no site oficial.
- Amparo Rede: demonstração com modelos sintéticos fechados e estado temporário isolado por sessão.
- Nenhum cadastro de usuárias, relato livre, candidatura, chat, GPS ou despacho de emergência.

O catálogo não confirma disponibilidade nem garante atendimento. A Rede é fictícia e não representa apoiadores reais.

## Tecnologias utilizadas

- Backend: C#, ASP.NET Core e .NET 10; arquitetura em Domain, Application, Infrastructure e API.
- Frontend: Angular 22 e TypeScript.
- Mapa: Leaflet 1.9.4 e tiles OpenStreetMap, carregados sob demanda. Ao carregar, o provedor recebe o IP e a origem do site.
- Publicação: Docker Compose na VPS HostGator, Nginx e Caddy com HTTPS.
- Testes: xUnit no backend e Vitest no frontend.

## Como executar e testar

Requisitos: .NET 10 SDK, Node.js compatível com o projeto e npm 11. Os comandos são executados manualmente pelo responsável.

Na raiz do repositório, para compilar e testar o backend:

```powershell
dotnet build Amparo.sln
dotnet test Amparo.sln --no-build
```

Para executar a API localmente:

```powershell
dotnet run --project src/backend/Amparo.Api/Amparo.Api.csproj --no-build --launch-profile http
```

Em outro terminal, validar o health check:

```powershell
$response = Invoke-WebRequest -Uri 'http://localhost:5164/health' -UseBasicParsing -TimeoutSec 10
$response.StatusCode
$response.Content
```

Na pasta `src/frontend`, instalar dependências com o lockfile, compilar e testar:

```powershell
Set-Location 'C:\Users\Caeta\Projetos\AMPARO\src\frontend'
npm.cmd ci
npm.cmd run build
npm.cmd test -- --watch=false
```

Não há variáveis de ambiente obrigatórias para a execução local descrita acima. As configurações de publicação e os comandos de operação estão em [docs/deploy-amparo.md](docs/deploy-amparo.md); não contêm credenciais.

## Percurso para avaliação

1. Abra a aplicação publicada e confira os canais oficiais e a busca do catálogo.
2. Consulte o catálogo e compare cobertura e lacunas; confira a lista e as fontes. O mapa é opcional.
3. Abra o Amparo Recomeço e confira prazo, público e fonte de uma oportunidade. A API pública é `GET /api/opportunities`.
4. Abra o Amparo Rede para ver os modelos fictícios. As ações são simuladas e isoladas por sessão.

Não interprete cobertura como disponibilidade de atendimento. Não use os exemplos da Rede como dados reais.

## Organização do projeto

Este repositório também conserva o DeployLab, iniciado em 14/12/2026 como uma API .NET mínima para validar publicação: responde em `/`, `/health` e `/version` e tem Dockerfile e Compose próprios. Não contém funcionalidades de negócio do AMPARO, não é usado pela aplicação publicada e não integra esta entrega. O histórico específico do AMPARO começa em 16/12/2026, data de início da competição; os arquivos do DeployLab foram preservados sem alterações. A configuração compartilhada de Nginx da VPS fica fora deste repositório.

- `src/backend/`: API e camadas de domínio, aplicação e infraestrutura.
- `src/frontend/`: aplicação Angular.
- `tests/`: testes unitários e de integração .NET.
- `docs/`: especificação, curadoria de dados, decisões, validações e material de submissão.
- `deploy/amparo/`: arquivos Docker e configuração de publicação do AMPARO.

## Documentação complementar

Consulte [docs/apresentacao.md](docs/apresentacao.md) para a descrição completa do projeto com prints, escolhida no lugar do vídeo de pitch. [docs/perguntas-projeto.md](docs/perguntas-projeto.md) contém as quatro respostas obrigatórias e a bibliografia. O [rascunho do e-mail de submissão](docs/email-submissao.md) registra os links e a observação sobre a propagação do domínio. A declaração de bibliotecas, templates e uso de IA está no fim das respostas.

Outras referências: [catálogo e mapa](docs/catalogo-inicial.md), [motor de cobertura](docs/motor-cobertura.md), [frontend](docs/frontend.md), [Amparo Rede](docs/rede-demo.md) e [deploy](docs/deploy-amparo.md).

## Limitações e próximos passos

- Catálogo inicial pequeno, sujeito a curadoria e confirmação institucional contínuas.
- O domínio próprio `amparo.dev.br` foi configurado; o endereço sslip.io permanece como alternativa provisória durante a propagação de DNS.
- Revisão completa de acessibilidade ainda pendente.
- O provedor externo de mapa recebe IP e origem quando a visitante pede o carregamento dos tiles.
- O health check confirma que a API está executando; não verifica catálogo, banco ou serviços externos.
- A inscrição nas oportunidades acontece fora do AMPARO. O catálogo não garante elegibilidade, vaga ou atendimento.
- Amparo Inteligência e integrações reais ficaram fora do protótipo.

## Materiais complementares

A apresentação descritiva e as três capturas da versão publicada estão em [docs/apresentacao.md](docs/apresentacao.md). As quatro respostas e a bibliografia estão em [docs/perguntas-projeto.md](docs/perguntas-projeto.md).
