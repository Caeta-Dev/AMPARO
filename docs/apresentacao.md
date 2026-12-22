# AMPARO — apresentação do projeto

> Nenhuma mulher precisa enfrentar a violência sozinha.

**Hackathon de Natal — Papo de Dev RJ 2026 · Tema: Segurança Pública**  
**Formato de apresentação:** descritivo completo com capturas de tela, sem vídeo ou pitch falado.  
**Aplicação:** [https://amparo.dev.br](https://amparo.dev.br)  
**Repositório:** [Caeta-Dev/AMPARO](https://github.com/Caeta-Dev/AMPARO)

## O problema

Informações sobre acolhimento, orientação jurídica, assistência e autonomia podem estar distribuídas entre diferentes instituições. Para encontrar opções, uma pessoa pode precisar navegar por várias fontes e comparar serviços por conta própria. O AMPARO parte desse problema de acesso à informação; não afirma que essa dificuldade foi medida nem promete reduzir violência ou feminicídios.

## A proposta

O AMPARO é um protótipo independente que reúne caminhos institucionais de apoio em uma jornada de consulta por município e tipo de serviço. A cidade-piloto é o Rio de Janeiro. A pessoa pode explorar informações sem criar conta e sem contar sua história: a consulta usa seleções fechadas de município e categorias.

O protótipo apresenta os canais oficiais 190, para perigo imediato, e 180, para orientação e denúncias. O AMPARO não recebe pedidos de socorro, não faz denúncias, não encaminha pessoas e não substitui os serviços oficiais.

## Como funciona

1. **Encontrar apoio:** a visitante escolhe o catálogo público ou a demonstração fictícia e seleciona município e categorias de apoio.
2. **Entender a cobertura:** o motor combina até três instituições do catálogo, informa as categorias cobertas e mostra lacunas. Cobertura significa compatibilidade temática dos registros; não confirma vaga, disponibilidade ou atendimento.
3. **Consultar instituições:** a lista mostra os serviços e suas fontes. Um mapa opcional apresenta apenas localização com coordenada validada; para o NUDEM, o ponto corresponde ao endereço público e não confirma a entrada do edifício. A lista textual continua disponível.
4. **Explorar o Recomeço:** oportunidades públicas são exibidas com fonte, público, requisitos, prazo e data de revisão. A inscrição ocorre no site oficial da instituição, fora do AMPARO. Registros vencidos ou sem revisão recente deixam de ser exibidos.
5. **Ver a Rede demonstrativa:** modelos fechados e sintéticos permitem observar um fluxo simulado. O estado é temporário e isolado por sessão; não há cadastro de pessoas, contato nem atendimento real. No MVP, a mesma sessão pode submeter e decidir o próprio registro, portanto a demonstração não representa moderação independente.

## Capturas da aplicação

As capturas abaixo foram feitas na versão publicada em 20/12/2026. Elas documentam a interface da aplicação; o endereço principal foi atualizado desde então para `amparo.dev.br`.

### Início e escolha do catálogo

A tela inicial apresenta canais oficiais, explica que a pessoa não precisa contar sua história e oferece a busca por opções fechadas.

![Tela inicial do AMPARO com canais 190 e 180, escolha de catálogo e busca por apoio](imagens/01-inicio-producao.jpg)

### Consulta, cobertura e mapa

O resultado reúne instituições compatíveis e lista textual. O mapa é opcional e informa que, ao carregá-lo, o provedor OpenStreetMap recebe o endereço IP e a origem do site. O marcador mostra um ponto de endereço do NUDEM, não a entrada do edifício.

![Resultado de consulta do catálogo público com lista de instituições, aviso de privacidade e mapa do endereço público do NUDEM](imagens/03-mapa-producao.jpg)

### Amparo Rede — demonstração fictícia

A Rede usa modelos fechados com identificação explícita de conteúdo fictício. Não representa apoiadores reais nem cria contatos ou atendimentos.

![Tela do Amparo Rede com modelos fictícios fechados e estado de sessão demonstrativa](imagens/02-rede-producao.jpg)

## Escopo e limites

- O catálogo inicial contém cinco instituições públicas do Rio de Janeiro e pode ficar desatualizado; confirme informações e condições diretamente com as fontes oficiais.
- A cobertura do catálogo não representa disponibilidade, vaga, elegibilidade, segurança ou garantia de proteção.
- O mapa depende de tiles do OpenStreetMap, solicitados apenas após ação da visitante. A lista de instituições não depende do mapa.
- Não há cadastro de usuárias, relatos livres, chat, candidatura, denúncia, despacho de emergência, GPS ou encaminhamento real.
- A demonstração da Rede é sintética e não deve ser confundida com uma rede de apoio real.
- Na Rede demonstrativa, a sessão que submete um registro também pode decidir sobre ele; isso diverge do requisito original de moderação independente.
- O catálogo e a experiência ainda precisam de validação contínua com as instituições e com pessoas especialistas em acessibilidade e atendimento.

## Implementação

O backend usa C#, ASP.NET Core e .NET 10, separado em Domain, Application, Infrastructure e API. O frontend usa Angular 22. Os catálogos público e sintético são JSONs versionados separados; o protótipo não usa banco de dados. O mapa usa Leaflet e tiles do OpenStreetMap. A aplicação é publicada em containers Docker na VPS HostGator, atrás de Nginx e Caddy com HTTPS.

O responsável confirmou builds do backend e frontend, 106 testes .NET aprovados e 19 testes frontend aprovados em 20/12/2026. Esses resultados são evidências históricas do responsável; esta apresentação não declara uma nova execução dos testes.

## Acesso e versão

- **Aplicação principal:** [https://amparo.dev.br](https://amparo.dev.br)
- **Endereço provisório:** [https://amparo.143-95-2-226.sslip.io](https://amparo.143-95-2-226.sslip.io)
- **Código-fonte:** [github.com/Caeta-Dev/AMPARO](https://github.com/Caeta-Dev/AMPARO)
- **Commit identificado no README:** [`0840f1c`](https://github.com/Caeta-Dev/AMPARO/commit/0840f1c56c02198c3644a9a27e459fcd9e7a36c4)

O domínio `amparo.dev.br` foi configurado no Registro.br perto do envio. A propagação de DNS demorou; durante a configuração, o endereço provisório sslip.io foi usado para acessar e validar a publicação. A VPS respondeu com HTTP 200 em `https://amparo.dev.br/health` e entregou o HTML da aplicação. Se o domínio próprio ainda falhar para algum avaliador por cache ou propagação, use o endereço provisório acima.

## Fontes e documentação

As fontes institucionais e os critérios de curadoria do catálogo estão em [docs/catalogo-inicial.md](catalogo-inicial.md). As quatro respostas do projeto e a bibliografia estão em [docs/perguntas-projeto.md](perguntas-projeto.md). A especificação funcional está em [docs/amparo-especificacao-tecnica.html](amparo-especificacao-tecnica.html).
