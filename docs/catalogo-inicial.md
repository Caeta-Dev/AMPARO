# Catálogo inicial

Este documento registra a consulta de catálogo por município e categoria e a origem do endereço e ponto municipal usados pelo mapa. O mapa sob demanda foi implementado e validado pelo responsável em build, testes e inspeção visual no navegador em 19/12/2026.

## Dados e origem

`public.json` e `demo.json` são recursos JSON separados, incorporados à biblioteca Infrastructure. Não há leitura de arquivo ou URL indicada pelo visitante, escrita em disco, banco de dados ou persistência de consultas.

O município-piloto é Rio de Janeiro, RJ, código 3304557, conferido na [API de localidades do IBGE](https://servicodados.ibge.gov.br/api/v1/localidades/municipios/3304557). Foram utilizados apenas código, nome e UF. Licença específica do conjunto de localidades ainda não foi registrada.

As categorias iniciais são jurídico, psicossocial, proteção, assistência social e qualificação, derivadas da especificação do projeto. As categorias proteção e assistência social não têm instituições no seed demonstrativo, permitindo exercitar resultados vazios. Ausência no catálogo não significa inexistência do serviço.

O catálogo público contém município, categorias e o primeiro registro institucional descrito abaixo. Uma seleção sem registros continua sendo resposta válida e não indica falha de integração. Novas instituições dependem da validação individual da fonte, licença, abrangência e campos públicos autorizados.

### Primeiro registro público: NUDEM

O NUDEM é um núcleo da Defensoria Pública do Estado do Rio de Janeiro voltado à defesa dos direitos das mulheres. Em 17/12/2026, a página [NUDEM — atendimento ao cidadão](https://defensoria.rj.def.br/Cidadao/NUDEM) foi consultada para confirmar o nome institucional e a atuação jurídica. A [página oficial de atendimento a mulheres em situação de violência doméstica](https://www.defensoria.rj.def.br/Cidadao/atendimento-vitimas-violencia-domestica) identifica o NUDEM como opção de atendimento. O registro foi transformado manualmente, sem cópia de texto editorial, em uma oferta `juridico` e `InPerson` no município do Rio de Janeiro.

O nome, a finalidade e o endereço público institucional foram cruzados com a página do NUDEM e uma [publicação recente da própria Defensoria](https://www.defensoria.rj.def.br/noticia/detalhes/32637-DPRJ-reune-rede-de-apoio-e-apresenta-atuacao-do-NUDEM-no-combate-a-violencia-contra-a-mulher). O endereço institucional foi incluído como `publicAddress` para consulta textual e busca opcional no OpenStreetMap. A categoria `protecao` não foi atribuída: atuação jurídica relativa a medidas protetivas não equivale a promessa de proteção imediata. Também não foram atribuídas categorias psicossocial, assistência social ou qualificação.

A [página de termos de uso da Defensoria](https://www.defensoria.rj.def.br/institucional/termos-de-uso) não declara licença específica para reutilização do conteúdo editorial. O campo `license` registra essa ausência explicitamente. Apenas fatos institucionais curtos foram resumidos com atribuição e referência oficial; não foram reproduzidos textos, imagens ou bases de dados. Não há telefone, e-mail pessoal, horário, vaga ou disponibilidade no seed nem na resposta. A coordenada pública de endereço e sua fonte municipal estão registradas abaixo. `Confirmed` e `confirmedOn` representam revisão editorial da fonte nesta data, não contato direto com o serviço nem confirmação operacional. A interface orienta a confirmar condições com a instituição.

O link “Pesquisar endereço no OpenStreetMap” abre uma busca pelo endereço institucional. O mapa integrado usa o ponto de endereço municipal abaixo, com fonte e limite de precisão explícitos.

### Localização pública do NUDEM

O endereço público do NUDEM foi geocodificado pelo serviço oficial SIURB/CADLOG da Prefeitura do Rio, mantido pelo Instituto Pereira Passos. A consulta do endereço `Avenida Marechal Câmara, 271, Centro` retornou o tipo `StreetAddress`, número 271 e coordenadas WGS84 latitude `-22.907662638811`, longitude `-43.170380270002`. O resultado é um ponto de endereço interpolado pela base municipal; não foi confirmado como entrada ou porta do edifício. A licença declarada pelo serviço é CC BY 4.0. Fontes: [metadados do geocodificador SIURB/CADLOG](https://pgeo3.rio.rj.gov.br/arcgis/rest/services/Geocode/Geocode_Logradouros/GeocodeServer/info/iteminfo) e [serviço WGS84](https://pgeo3.rio.rj.gov.br/arcgis/rest/services/Geocode/Geocode_Logradouros_WGS84/GeocodeServer). A coordenada estática e sua fonte acompanham o registro público; não há geocodificação em tempo de execução.

O mapa é carregado somente após ação da pessoa e usa tiles do OpenStreetMap. A interface informa que o provedor de tiles recebe o IP e a origem do site; o componente envia apenas a origem como Referer por política específica do tile layer. A atribuição visível é “© OpenStreetMap contributors”, com link para os direitos autorais. O uso depende da [política pública de tiles OSM](https://operations.osmfoundation.org/policies/tiles/), não possui SLA, segue cache headers e não adiciona parâmetros para contornar cache. Leaflet 1.9.4 está fixado no projeto sob licença BSD-2-Clause. A lista textual permanece disponível sem carregar o mapa; não há GPS, geocodificação do visitante, direções ou alegação de rota segura. Consulte também as [diretrizes de atribuição OSM](https://www.openstreetmap.org/copyright).

Em 19/12/2026, o responsável apresentou `dotnet build Amparo.sln` concluído em 4,7 segundos e `dotnet test Amparo.sln --no-build` com 97 testes aprovados, zero falhas e zero ignorados. No frontend, apresentou build Angular concluído em 2,626 segundos e 19 testes aprovados em 2,92 segundos. O build registra o aviso CommonJS do Leaflet, sem falhar. Uma captura do navegador confirmou tiles, marcador, aviso de privacidade e fonte da coordenada. Depois da captura, a atribuição repetida fora do mapa foi removida; o responsável repetiu build e testes do frontend com sucesso. A captura confirma o mapa carregado antes dessa pequena revisão visual, mas não mostra a página após a remoção da repetição.

Após a inclusão do endereço, o responsável apresentou `dotnet build Amparo.sln` concluído em 17,5 segundos e `dotnet test Amparo.sln --no-build` com 93 testes aprovados, zero falhas e zero ignorados, em 10,6 segundos. Os testes verificam que o endereço público consta nas respostas do NUDEM e que o catálogo sintético não o recebe. A busca externa no navegador ainda não foi conferida manualmente.

O registro entra no catálogo público separado dos três modelos fictícios. Pela regra de revisão configurada, sai automaticamente das respostas após 30 dias sem atualização da fonte e da data de confirmação editorial. O prazo técnico não substitui nova verificação de informação crítica antes da publicação do protótipo.

O catálogo de demonstração contém três modelos elaborados para o AMPARO.

| Identificador | Categorias | Modalidade |
| --- | --- | --- |
| demo-instituicao-a | Jurídico e psicossocial | Presencial |
| demo-instituicao-b | Qualificação | Remota |
| demo-instituicao-c | Jurídico | Híbrida |

Todos os modelos têm abrangência fictícia no município-piloto. Não há nomes de pessoas, endereços, coordenadas, telefones, links de contato ou horários. Os registros não correspondem a instituições existentes. A origem dos modelos é este documento e os JSONs versionados. A indicação de autoria do conteúdo sintético não define uma licença geral do repositório.

Datas e estados de confirmação nos registros sintéticos são valores fixos do cenário de demonstração, com referência em 16/12/2026. Não representam consulta a uma instituição real. Respostas de lista e detalhe incluem `isSynthetic` e o rótulo “Dado fictício — demonstração”.

## Contratos

| GET | Resultado |
| --- | --- |
| /api/municipalities | Município-piloto configurado |
| /api/categories | Categorias fechadas |
| /api/institutions | Instituições públicas elegíveis; neste recorte, NUDEM para apoio jurídico |
| /api/institutions/{id} | Detalhe público elegível ou 404 |
| /api/demo/municipalities | Município usado na demonstração |
| /api/demo/categories | Categorias usadas na demonstração |
| /api/demo/institutions | Instituições fictícias elegíveis |
| /api/demo/institutions/{id} | Detalhe fictício identificado ou 404 |

Listas usam o envelope `isSynthetic`, `demonstrationLabel` e `items`. Detalhes contêm DTO restrito com identificação, município-sede, estado, confirmação, origem, ofertas e aviso de disponibilidade. `publicLocation` só é preenchido para registro público com coordenada e fonte municipal validadas; é nulo nos registros sintéticos.

Listas de instituições aceitam somente `municipalityId` e `categoryId`, ambos opcionais. Valores devem existir na seleção fechada. A combinação de filtros deve corresponder à mesma oferta de serviço. Município-sede e abrangência de uma oferta são conceitos separados.

Parâmetros desconhecidos, repetidos, vazios ou maiores que 80 caracteres recebem 400 com ProblemDetails, sem reproduzir valores enviados. Os demais endpoints do catálogo não aceitam query parameters. Ids de detalhe maiores que 80 caracteres recebem 400. Um registro inexistente, inelegível ou pertencente ao outro catálogo recebe 404.

O visitante não pode alternar catálogo por parâmetro. A separação é feita pelas rotas e pelos recursos JSON. O leitor recusa versão de schema incorreta, campos JSON desconhecidos, ids duplicados, referências inconsistentes ou mistura de classificação sintética. Falhas inesperadas recebem resposta 500 genérica, distinta de lista vazia.

## Elegibilidade e privacidade

As consultas excluem registros não publicados, suspensos, pendentes, sem fonte, sem confirmação datada, sem ofertas ou com datas futuras. Para instituições públicas, a fonte precisa usar HTTPS e tanto consulta quanto confirmação devem estar dentro do intervalo configurado em `Catalog:ReviewIntervalDays`, inicialmente 30 dias, incluindo o limite. Esse filtro técnico não substitui a validação editorial das fontes e da licença.

Nos exemplos sintéticos, o prazo de revisão não expira, pois não há informação operacional real a confirmar. O isolamento, a marcação fictícia e os demais critérios continuam aplicáveis.

As respostas do catálogo usam `Cache-Control: no-store`. A aplicação não adiciona logging HTTP de consultas ou payloads, telemetria, geolocalização, armazenamento de buscas ou cookies. Logs do servidor, proxy e hospedagem ainda precisam de revisão antes da publicação. Não há alegação de anonimato absoluto.

O endpoint de demonstração é somente leitura. Ele não constitui o sandbox administrativo de moderação, que será implementado em outro incremento com autorização e isolamento de sessão.

## Aceite e evidências de validação

O catálogo cobre RN-03 a RN-07 na parte da API e oferece uma base textual para RN-14. Acessibilidade do mapa e a renderização em navegador ainda aguardam validação manual.

Os testes preparados cobrem elegibilidade, prazo de revisão, isolamento dos catálogos, filtros pela abrangência da oferta, desempate estável por id, ausência de resultados, dados fictícios marcados, fontes, respostas 400/404 e health check. Os testes HTTP iniciam Kestrel em porta dinâmica de loopback e encerram a aplicação ao terminar. Não há dependência nova de pacote.

Antes da inclusão do NUDEM, o responsável apresentou duas consultas HTTP manuais. `/api/institutions` retornou `isSynthetic=false` e lista vazia; esse resultado não descreve mais o seed atual. `/api/demo/institutions?categoryId=juridico` retornou as instituições A e C, com marcação fictícia, fontes locais e ofertas esperadas. Após a inclusão, apresentou `GET /api/institutions` com HTTP 200 e apenas `nudem-rj`, classificado como público, com fonte oficial, data de consulta, apoio jurídico presencial e aviso para confirmar condições. A resposta incluiu `Cache-Control: no-store,no-cache`.

O responsável apresentou `dotnet build Amparo.sln` concluído com sucesso em 12,1 segundos e `dotnet test Amparo.sln --no-build` com 42 testes aprovados, zero falhas e zero ignorados, em 5,5 segundos. Também confirmou a API iniciada na porta 5164 em Development. A execução HTTP local e os testes de integração emitiram o aviso de porta HTTPS não determinada. HTTPS e hospedagem continuam sem validação.

Após a inclusão do NUDEM, o responsável apresentou novo `dotnet build Amparo.sln` concluído em 14,7 segundos e `dotnet test Amparo.sln --no-build` com 93 testes aprovados, zero falhas e zero ignorados, em 7,0 segundos. Os testes incluem a resposta pública do catálogo e a prévia de cobertura com jurídico coberto e lacunas explícitas. O perfil HTTP dos testes ainda emite aviso de porta HTTPS não determinada. O Codex não executou esses comandos.

Conforme o fluxo combinado, os comandos de verificação são executados pelo responsável na raiz do projeto, após encerrar qualquer instância anterior da API.

```powershell
dotnet build Amparo.sln
dotnet test Amparo.sln --no-build
dotnet run --project src/backend/Amparo.Api/Amparo.Api.csproj --no-build --launch-profile http
```

Com a API iniciada, em outro terminal PowerShell, testar os exemplos abaixo.

```powershell
$baseUri = 'http://localhost:5164'
Invoke-RestMethod -Uri "$baseUri/api/demo/institutions?municipalityId=3304557&categoryId=juridico" | ConvertTo-Json -Depth 8
Invoke-RestMethod -Uri "$baseUri/api/institutions" | ConvertTo-Json -Depth 8
```

O primeiro resultado deve trazer A e C, com marcação fictícia e fontes locais. O segundo deve trazer `isSynthetic=false` e apenas `nudem-rj`, enquanto a fonte estiver dentro do prazo de revisão configurado. Exemplos adicionais estão em `src/backend/Amparo.Api/Amparo.Api.http`.

Nenhuma operação de Git ou alteração de DeployLab, Dockerfile ou Compose faz parte deste incremento.
