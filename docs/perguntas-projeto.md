# Entendimento do projeto — AMPARO

[← Apresentação do projeto](../README.md)

## 1. O que motivou você a fazer esse projeto?

Escolhi trabalhar a dificuldade de encontrar e comparar serviços institucionais de apoio a mulheres em situação de violência. A proposta parte da observação de que acolhimento, orientação jurídica, assistência e oportunidades de autonomia podem estar distribuídos entre diferentes instituições; reunir informações verificáveis pode tornar a busca menos fragmentada. Esta é a motivação do projeto, não uma medição de quantas mulheres enfrentam essa barreira.

O AMPARO não pede que a visitante conte o que aconteceu para consultar o catálogo. Em situação de emergência, apresenta o 190; para orientação e denúncias, apresenta o Ligue 180, de acordo com as orientações oficiais (B2). A plataforma não recebe chamados nem substitui os serviços públicos.

## 2. Qual o impacto social do seu projeto?

O público principal são mulheres que procuram opções institucionais de apoio e pessoas de confiança que as ajudam a encontrar esses recursos. O resultado pretendido é facilitar a descoberta de alternativas e tornar visíveis as lacunas deste catálogo inicial. O AMPARO não determina qual alternativa seguir, não promete vagas e não afirma que sua demonstração reduziu violência ou feminicídios.

O protótipo foi construído para o Rio de Janeiro. O catálogo publicado reúne cinco serviços institucionais documentados com fontes oficiais: NUDEM, CEAM/NEAP Chiquinha Gonzaga, CEAM/NEAP Tia Gaúcha, CIAM Márcia Lyra e Centro de Referência de Mulheres da Maré Carminha Rosa. A Rede permanece sintética e isolada por sessão. O Recomeço lista formações públicas com fonte, prazo, público e data de revisão; não recebe candidaturas.

O impacto ainda não foi medido com usuárias ou encaminhamentos reais. Próximas avaliações podem medir, com participação voluntária e sem coletar relatos pessoais, se as pessoas encontram e compreendem informações oficiais, além de acompanhar a cobertura e a atualização das fontes do catálogo. A expansão para outros municípios depende de curadoria local e parcerias verificáveis. Resultados de proteção ou autonomia só poderiam ser avaliados com organizações responsáveis e métodos apropriados.

## 3. Como o seu projeto funciona?

1. A visitante escolhe o município e tipos de apoio em opções fechadas, sem cadastro nem relato pessoal.
2. O motor consulta o catálogo e demonstra combinações de serviços, categorias cobertas e lacunas. A cobertura expressa compatibilidade temática do catálogo; não indica disponibilidade nem garante atendimento.
3. A tela apresenta a lista de instituições e suas fontes. O mapa opcional mostra somente endereços com coordenadas oficiais conferidas; por enquanto, o ponto do NUDEM foi validado pelo geocodificador SIURB/CADLOG da Prefeitura do Rio. É um ponto de endereço, não uma confirmação da entrada do edifício (B5).
4. O mapa usa tiles do OpenStreetMap somente após a visitante pedir para carregá-lo. Nesse momento, o provedor recebe o endereço IP e a origem do site. A atribuição do mapa permanece visível; a lista continua disponível sem o mapa (B6).
5. Amparo Recomeço apresenta oportunidades públicas de instituições, separando editais com prazo publicado de catálogos sem inscrição confirmada. A inscrição ocorre no site da instituição, fora do AMPARO. Registros vencidos ou sem revisão recente são ocultados. Amparo Rede permite submeter e moderar modelos fechados fictícios; o estado é temporário e isolado por sessão. No MVP, a sessão que submeteu também pode decidir o próprio registro; isso diverge da RN-09 original e não representa moderação independente. Nenhum fluxo contata uma instituição ou pessoa.

O backend usa C# e ASP.NET Core no .NET 10, com camadas Domain, Application, Infrastructure e API. O catálogo público e o catálogo sintético são JSONs versionados separados; não há banco de dados. A interface usa Angular 22. Leaflet 1.9.4 apresenta os tiles do OpenStreetMap. A solução é publicada em containers Docker na VPS HostGator, com Nginx e Caddy. A lista de dependências diretas está declarada nos arquivos de projeto e lockfiles, e resumida abaixo.

Em 20/12/2026, o responsável confirmou `dotnet build Amparo.sln` concluído com sucesso e `dotnet test Amparo.sln --no-build` com 106 testes aprovados e zero falhas. Também confirmou `npm.cmd run build` e `npm.cmd test -- --watch=false`, com build concluído e 19 testes aprovados; o build emitiu aviso CommonJS do Leaflet. Na conferência local pelo navegador, a nota de privacidade apareceu antes da jornada e uma consulta de Rio de Janeiro + Apoio jurídico retornou cinco instituições, com uma categoria coberta na primeira alternativa. Após o deploy anterior, `/health` respondeu HTTP 200, a API pública retornou os cinco registros e o favicon SVG foi verificado por HTTP 200. Builds e testes foram executados pelo responsável, não pelo Codex.

**Limitações atuais:** o catálogo público reúne cinco instituições; somente o NUDEM possui coordenada geográfica validada, e a localização não confirma a porta de entrada. Horário e disponibilidade não são publicados; não há cadastro de usuárias, denúncias, chat, despacho, GPS, aconselhamento de risco, candidatura, adesão real de apoiadores ou garantia de segurança. A interface informa que não é possível prometer sigilo e que os logs técnicos da hospedagem ainda não foram revisados. A avaliação completa de acessibilidade e a validação institucional do catálogo também continuam pendentes.

## 4. Faça o pitch do seu projeto

### Roteiro para vídeo de até 90 segundos

Uma mulher não deveria precisar contar sua história várias vezes só para descobrir onde buscar apoio. O AMPARO organiza uma busca por município e tipo de apoio, combina serviços do catálogo e mostra suas lacunas. A primeira versão apresenta os canais oficiais 190 e 180, cinco serviços institucionais do Rio e um mapa opcional com lista textual. Para demonstrar a Rede e oportunidades de autonomia sem expor ninguém, usamos somente modelos fictícios: não há atendimento, contato ou candidatura real. O AMPARO não recebe pedidos de socorro, não promete vagas e não escolhe pela mulher; oferece informações para que ela avalie como seguir. O próximo passo é validar acessibilidade e ampliar o catálogo com fontes institucionais verificadas. AMPARO: nenhuma mulher precisa enfrentar a violência sozinha.

**Situação:** roteiro preparado; vídeo ainda não gravado. Para o formato descritivo, as capturas abaixo foram feitas na versão publicada em 20/12/2026. O mapa foi carregado com autorização, após o aviso de que o OpenStreetMap recebe o IP e a origem do site.

### Capturas para a descrição completa

- [x] Tela inicial publicada com canais oficiais e busca.

![Versão publicada: início, canais oficiais e busca](imagens/01-inicio-producao.jpg)

- [x] Consulta pública do Rio de Janeiro, com marcador do NUDEM, fonte da geocodificação e atribuição visíveis no mapa publicado.

![Versão publicada: resultado do catálogo e mapa do NUDEM](imagens/03-mapa-producao.jpg)

- [x] Demonstração da Rede publicada com rótulo fictício, modelos fechados e isolamento de sessão.

![Versão publicada: Amparo Rede demonstrativo](imagens/02-rede-producao.jpg)

## Bibliografia

### B1 — Hackathon de Natal — Papo de Dev RJ: desafio, regras e modelo de perguntas

- Autor ou instituição: Organização Papo de Dev RJ.
- Publicação: edição 2026; consultada em 19/12/2026.
- Link: [repositório oficial do evento](https://github.com/thaissacarvalho/hackaton-natal-papo-de-dev), [desafio](https://github.com/thaissacarvalho/hackaton-natal-papo-de-dev/blob/main/docs/desafio.md), [regras](https://github.com/thaissacarvalho/hackaton-natal-papo-de-dev/blob/main/docs/regras.md) e [modelo das quatro perguntas](https://github.com/thaissacarvalho/hackaton-natal-papo-de-dev/blob/main/templates/perguntas-projeto.md).
- Informação utilizada: tema Segurança Pública, participação individual, documentação exigida e formato de pitch.
- Onde foi utilizada: perguntas 1–4 e declaração de ferramentas.

### B2 — Ligue 180 — Central de Atendimento à Mulher

- Autor ou instituição: Ministério das Mulheres, Governo Federal.
- Publicação: página institucional; consultada em 19/12/2026.
- Link: [gov.br/mulheres/ligue180](https://www.gov.br/mulheres/pt-br/ligue180).
- Informação utilizada: finalidade de orientação e denúncia do 180 e orientação de acionar a Polícia Militar pelo 190 em emergências.
- Onde foi utilizada: perguntas 1 e 3, canais oficiais na interface.

### B3 — NUDEM — atendimento ao cidadão

- Autor ou instituição: Defensoria Pública do Estado do Rio de Janeiro.
- Publicação: página institucional; consulta registrada em 17/12/2026.
- Link: [defensoria.rj.def.br/Cidadao/NUDEM](https://defensoria.rj.def.br/Cidadao/NUDEM).
- Informação utilizada: identificação institucional e referência de atuação jurídica; fatos resumidos com atribuição, sem reutilizar texto editorial.
- Onde foi utilizada: perguntas 2 e 3 e registro público do catálogo.

### B4 — Atendimento a vítimas de violência doméstica

- Autor ou instituição: Defensoria Pública do Estado do Rio de Janeiro.
- Publicação: página institucional; consulta registrada em 17/12/2026.
- Link: [defensoria.rj.def.br/Cidadao/atendimento-vitimas-violencia-domestica](https://www.defensoria.rj.def.br/Cidadao/atendimento-vitimas-violencia-domestica).
- Informação utilizada: contexto para identificar o NUDEM como opção de orientação jurídica.
- Onde foi utilizada: pergunta 3 e curadoria do catálogo público.

### B5 — Geocodificador SIURB/CADLOG, Prefeitura do Rio

- Autor ou instituição: Instituto Pereira Passos, Prefeitura da Cidade do Rio de Janeiro.
- Publicação: serviço geográfico; consultado em 19/12/2026.
- Licença: CC BY 4.0, conforme metadados do serviço.
- Link: [metadados do geocodificador](https://pgeo3.rio.rj.gov.br/arcgis/rest/services/Geocode/Geocode_Logradouros/GeocodeServer/info/iteminfo) e [serviço WGS84](https://pgeo3.rio.rj.gov.br/arcgis/rest/services/Geocode/Geocode_Logradouros_WGS84/GeocodeServer).
- Informação utilizada: ponto WGS84 do endereço público Avenida Marechal Câmara, 271, Centro; o resultado é de endereço e não confirma a entrada do edifício.
- Onde foi utilizada: pergunta 3 e `publicLocation` do registro `nudem-rj`.

### B6 — OpenStreetMap: direitos autorais e política de uso de tiles

- Autor ou instituição: OpenStreetMap Foundation e colaboradores.
- Publicação: documentação online; consultada em 19/12/2026.
- Link: [direitos autorais e licença](https://www.openstreetmap.org/copyright) e [política de tiles](https://operations.osmfoundation.org/policies/tiles/).
- Informação utilizada: atribuição obrigatória, uso do serviço de tiles, envio de Referer e respeito aos cabeçalhos de cache; o serviço público de tiles é best effort e não tem SLA.
- Onde foi utilizada: pergunta 3 e implementação do mapa.

### B7 — API de localidades do IBGE: município 3304557

- Autor ou instituição: Instituto Brasileiro de Geografia e Estatística.
- Publicação: API de localidades; consultada em 16/12/2026.
- Link: [município do Rio de Janeiro](https://servicodados.ibge.gov.br/api/v1/localidades/municipios/3304557).
- Informação utilizada: código, nome e UF do município-piloto.
- Onde foi utilizada: pergunta 3 e opções do catálogo.

### B8 — Leaflet 1.9.4

- Autor ou instituição: Leaflet contributors.
- Publicação: documentação da versão 1.9.4; consultada em 19/12/2026.
- Licença do pacote: BSD-2-Clause.
- Link: [referência da API](https://leafletjs.com/reference-1.9.4.html) e [repositório/licença](https://github.com/Leaflet/Leaflet).
- Informação utilizada: renderização de mapa, marcadores, navegação por teclado e atribuição da camada.
- Onde foi utilizada: pergunta 3 e interface do mapa.

### B9 — Bibliotecas e ferramentas de desenvolvimento

- Autor ou instituição: Microsoft, Angular, OpenJS Foundation, xUnit, Vitest e demais mantenedores indicados nos projetos.
- Publicação: dependências registradas nos arquivos `*.csproj`, `src/frontend/package.json` e `src/frontend/package-lock.json`; consultadas em 19/12/2026.
- Link ou identificação: [ASP.NET Core](https://learn.microsoft.com/aspnet/core/), [Angular](https://angular.dev/), [RxJS](https://rxjs.dev/), [xUnit](https://xunit.net/) e manifests versionados do repositório.
- Informação utilizada: framework e ferramentas usadas para desenvolver e validar a aplicação.
- Onde foi utilizada: pergunta 3 e declaração a seguir.

### B10 — Centros e Núcleos Especializados de Atendimento Psicoterapêutico

- Autor ou instituição: Prefeitura da Cidade do Rio de Janeiro, Portal Rio 1746.
- Publicação: página de serviço; consultada em 19/12/2026.
- Link: [CEAMs e NEAPs](https://www.1746.rio/hc/pt-br/articles/10822525921051-Centros-e-N%C3%BAcleos-Especializados-de-Atendimento-Psicoterap%C3%AAutico-CEAMs-e-NEAPs).
- Informação utilizada: serviços e endereço público de CEAM/NEAP Chiquinha Gonzaga e Tia Gaúcha.
- Onde foi utilizada: pergunta 2, pergunta 3 e catálogo público.

### B11 — Secretaria de Estado da Mulher — CIAM Márcia Lyra

- Autor ou instituição: Governo do Estado do Rio de Janeiro, Secretaria de Estado da Mulher.
- Publicação: página institucional; consultada em 19/12/2026.
- Link: [CIAM Márcia Lyra e rede estadual](https://www.rj.gov.br/secmulher/node/404).
- Informação utilizada: atendimento social, jurídico e psicológico e endereço do CIAM.
- Onde foi utilizada: perguntas 2 e 3 e catálogo público.

### B12 — Centro de Referência de Mulheres da Maré Carminha Rosa

- Autor ou instituição: Universidade Federal do Rio de Janeiro, NEPP-DH/CFCH.
- Publicação: página institucional; consultada em 19/12/2026.
- Link: [apresentação do CRMM-CR](https://crmm.nepp-dh.ufrj.br/apresentacao.html); endereço também consta na [rede de atendimento do CEDIM-RJ](https://www.cedim.rj.gov.br/servicos.asp).
- Informação utilizada: atendimento psicossocial e jurídico e localização pública na Vila do João, Maré.
- Onde foi utilizada: perguntas 2 e 3 e catálogo público.

### B13 — Formações e oportunidades públicas

- **FAETEC Realengo:** [notícia institucional da unidade e cursos gratuitos](https://www.faetec.rj.gov.br/faetec-inaugura-escola-em-realengo-com-dez-cursos-gratuitos-e-340-vagas-por-semestre/). A notícia não confirma inscrições abertas nem requisitos individuais; o catálogo exibe “consulte próximas turmas”.
- **Fiocruz e Ministério das Cidades:** [programa Periferia pelas Mulheres e editais](https://www.gov.br/cidades/pt-br/assuntos/noticias-1/noticia-mcid-n-2422/). Inclui mestrado profissional presencial e especialização EaD; ambos exigem graduação. Público, prazos e condições dependem dos editais e podem ser alterados.
- **UFRRJ e Ministério das Mulheres:** [especialização em Políticas Públicas e Enfrentamento à Violência de Gênero](https://www.gov.br/mulheres/pt-br/central-de-conteudos/noticias/2026/dezembro/especializacao-em-politicas-publicas-e-enfrentamento-a-violencia-de-genero-recebe-inscricoes-ate-28-de-dezembro). Inscrições anunciadas até 28/12/2026; exige graduação e pertencimento aos segmentos específicos definidos no edital. Não é oportunidade aberta ao público geral.
- **Curadoria:** revisão registrada em 19/12/2026. Prazos vencidos são removidos pela API; registros sem revisão nos últimos 30 dias também deixam de ser exibidos. A inscrição ocorre fora do AMPARO, no site oficial.

## Declaração de tecnologias, bibliotecas, templates e IA

- **Backend:** C# / ASP.NET Core .NET 10. O pacote direto da API é `Microsoft.AspNetCore.OpenApi` 10.0.16.
- **Testes .NET:** xUnit 2.9.3, `Microsoft.NET.Test.Sdk` 17.14.1, `xunit.runner.visualstudio` 3.1.4 e `coverlet.collector` 6.0.4.
- **Frontend:** Angular 22, RxJS 7.8, tslib 2.3 e Leaflet 1.9.4. Tipos Leaflet 1.9.23. Ferramentas de desenvolvimento incluem TypeScript 6.0.2, Vitest 4, jsdom 28 e Prettier 3.8; versões resolvidas constam no lockfile.
- **Publicação:** Docker com imagens oficiais .NET 10, Node 26, Nginx 1.28 e Caddy 2.11.9; imagens versionadas nos arquivos Docker e Compose.
- **Modelos usados:** templates-base do `dotnet new` e Angular CLI para estrutura inicial; modelo oficial do evento usado como referência para esta documentação. A interface e os módulos do protótipo foram desenvolvidos para o AMPARO.
- **IA generativa:** OpenAI Codex foi usado como apoio à implementação e revisão de código, elaboração de testes e documentação. O responsável revisou as alterações, executou builds e testes e operou o deploy. Não foi usada IA para aconselhamento individual, classificação de risco ou decisão sobre pessoas.
