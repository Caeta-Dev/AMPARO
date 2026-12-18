# Catálogo inicial

Este incremento implementa a consulta de catálogo por município e categoria. O [motor de cobertura](motor-cobertura.md) foi implementado em incremento posterior, com build, testes e cenário HTTP demonstrativo confirmados pelo responsável. A [primeira interface com SOS e lista](frontend.md) foi implementada em outro incremento e aguarda validação. O mapa permanece pendente.

## Dados e origem

`public.json` e `demo.json` são recursos JSON separados, incorporados à biblioteca Infrastructure. Não há leitura de arquivo ou URL indicada pelo visitante, escrita em disco, banco de dados ou persistência de consultas.

O município-piloto é Rio de Janeiro, RJ, código 3304557, conferido na [API de localidades do IBGE](https://servicodados.ibge.gov.br/api/v1/localidades/municipios/3304557). Foram utilizados apenas código, nome e UF. Licença específica do conjunto de localidades ainda não foi registrada. Nenhuma instituição real foi importada e a validação de fontes institucionais continua pendente.

As categorias iniciais são jurídico, psicossocial, proteção, assistência social e qualificação, derivadas da especificação do projeto. As categorias proteção e assistência social não têm instituições no seed demonstrativo, permitindo exercitar resultados vazios. Ausência no catálogo não significa inexistência do serviço.

O catálogo público contém município e categorias, com lista vazia de instituições. Isso é uma resposta válida e não indica falha de integração. Novas instituições reais dependem da validação individual da fonte, licença, abrangência e campos públicos autorizados.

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
| /api/institutions | Instituições públicas elegíveis, inicialmente nenhuma |
| /api/institutions/{id} | Detalhe público elegível ou 404 |
| /api/demo/municipalities | Município usado na demonstração |
| /api/demo/categories | Categorias usadas na demonstração |
| /api/demo/institutions | Instituições fictícias elegíveis |
| /api/demo/institutions/{id} | Detalhe fictício identificado ou 404 |

Listas usam o envelope `isSynthetic`, `demonstrationLabel` e `items`. Detalhes contêm DTO restrito com identificação, município-sede, estado, confirmação, origem, ofertas e aviso de disponibilidade.

Listas de instituições aceitam somente `municipalityId` e `categoryId`, ambos opcionais. Valores devem existir na seleção fechada. A combinação de filtros deve corresponder à mesma oferta de serviço. Município-sede e abrangência de uma oferta são conceitos separados.

Parâmetros desconhecidos, repetidos, vazios ou maiores que 80 caracteres recebem 400 com ProblemDetails, sem reproduzir valores enviados. Os demais endpoints do catálogo não aceitam query parameters. Ids de detalhe maiores que 80 caracteres recebem 400. Um registro inexistente, inelegível ou pertencente ao outro catálogo recebe 404.

O visitante não pode alternar catálogo por parâmetro. A separação é feita pelas rotas e pelos recursos JSON. O leitor recusa versão de schema incorreta, campos JSON desconhecidos, ids duplicados, referências inconsistentes ou mistura de classificação sintética. Falhas inesperadas recebem resposta 500 genérica, distinta de lista vazia.

## Elegibilidade e privacidade

As consultas excluem registros não publicados, suspensos, pendentes, sem fonte, sem confirmação datada, sem ofertas ou com datas futuras. Para instituições públicas, a fonte precisa usar HTTPS e tanto consulta quanto confirmação devem estar dentro do intervalo configurado em `Catalog:ReviewIntervalDays`, inicialmente 30 dias, incluindo o limite. Esse filtro técnico não substitui a validação editorial das fontes e da licença.

Nos exemplos sintéticos, o prazo de revisão não expira, pois não há informação operacional real a confirmar. O isolamento, a marcação fictícia e os demais critérios continuam aplicáveis.

As respostas do catálogo usam `Cache-Control: no-store`. A aplicação não adiciona logging HTTP de consultas ou payloads, telemetria, geolocalização, armazenamento de buscas ou cookies. Logs do servidor, proxy e hospedagem ainda precisam de revisão antes da publicação. Não há alegação de anonimato absoluto.

O endpoint de demonstração é somente leitura. Ele não constitui o sandbox administrativo de moderação, que será implementado em outro incremento com autorização e isolamento de sessão.

## Aceite e evidências de validação

O incremento cobre RN-03 a RN-07 na parte da API e oferece uma base textual para RN-14. Acessibilidade da interface e mapa ainda não podem ser avaliados.

Os testes preparados cobrem elegibilidade, prazo de revisão, isolamento dos catálogos, filtros pela abrangência da oferta, desempate estável por id, ausência de resultados, dados fictícios marcados, fontes, respostas 400/404 e health check. Os testes HTTP iniciam Kestrel em porta dinâmica de loopback e encerram a aplicação ao terminar. Não há dependência nova de pacote.

O responsável apresentou as saídas de duas consultas HTTP manuais. `/api/institutions` retornou `isSynthetic=false` e lista vazia. `/api/demo/institutions?categoryId=juridico` retornou as instituições A e C, com marcação fictícia, fontes locais e ofertas esperadas.

O responsável apresentou `dotnet build Amparo.sln` concluído com sucesso em 12,1 segundos e `dotnet test Amparo.sln --no-build` com 42 testes aprovados, zero falhas e zero ignorados, em 5,5 segundos. Também confirmou a API iniciada na porta 5164 em Development. A execução HTTP local e os testes de integração emitiram o aviso de porta HTTPS não determinada. HTTPS e hospedagem continuam sem validação.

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

O primeiro resultado deve trazer A e C, com marcação fictícia e fontes locais. O segundo deve trazer `isSynthetic=false` e `items=[]`. Exemplos adicionais estão em `src/backend/Amparo.Api/Amparo.Api.http`.

Nenhuma operação de Git ou alteração de DeployLab, Dockerfile ou Compose faz parte deste incremento.
