# AMPARO

Nenhuma mulher precisa enfrentar a violência sozinha.

Protótipo do Hackathon de Natal Papo de Dev RJ 2026 para facilitar a descoberta de serviços institucionais de apoio, com Rio de Janeiro como cidade-piloto. Projeto independente, sem operação de atendimento real.

## Estado da implementação

A solução `Amparo.sln` inclui os quatro projetos do backend e os dois projetos de testes. As referências seguem estas responsabilidades.

- Domain permanece independente.
- Application referencia Domain.
- Infrastructure referencia Application e tem acesso transitivo ao Domain.
- API referencia Application e Infrastructure.
- UnitTests referencia Domain e Application.
- IntegrationTests referencia API.

A API oferece `GET /health` usando os health checks do ASP.NET Core. A resposta esperada é HTTP 200 com corpo `Healthy`, sem detalhes internos. O endpoint verifica somente a execução da aplicação, sem verificar catálogo, banco ou serviços externos.

O catálogo inicial implementa município, categorias, ofertas, metadados de origem e filtros. As rotas `/api/demo` usam três instituições fictícias identificadas. O catálogo público inclui um primeiro registro institucional, o NUDEM da Defensoria Pública do RJ, para apoio jurídico presencial no município-piloto. A fonte foi consultada no portal oficial, mas isso não confirma funcionamento ou disponibilidade em tempo real. Consulte [a curadoria e suas limitações](docs/catalogo-inicial.md).

O motor de cobertura está implementado em `POST /api/coverage/preview` e `POST /api/demo/coverage/preview`, com combinações de até três instituições, categorias cobertas, lacunas e modalidade opcional. O responsável confirmou build e testes sem falhas neste incremento. Consulte [contrato, decisões e exemplos do motor](docs/motor-cobertura.md).

O responsável confirmou manualmente a primeira alternativa demonstrativa A+B para jurídico, psicossocial e qualificação, com `coveredCount=3`, nenhuma lacuna, marcação fictícia e metadados de origem. Também informou que `dotnet build Amparo.sln` e `dotnet test Amparo.sln --no-build` passaram sem falhas. A quantidade total de testes e os tempos dessa execução não foram informados. Os 42 testes registrados abaixo correspondem ao incremento anterior do catálogo.

A primeira interface Angular está implementada em `src/frontend`, com canais oficiais, seleção fechada, demonstração explícita, alternativas e lista de instituições. O responsável confirmou instalação, build de produção concluído em 3,064 segundos e 17 testes aprovados. O Codex realizou revisão parcial no navegador, conferindo demonstração, lacunas, troca de modo, resultado público vazio e apresentação em largura estreita. Consulte [execução, evidências e critérios de validação do frontend](docs/frontend.md).

O mural Amparo Recomeço foi adicionado à interface com três oportunidades estritamente fictícias, filtro fechado por modalidade e nenhuma candidatura. O responsável apresentou build de produção concluído em 2,701 segundos. A primeira execução dos 19 testes teve 18 aprovações e uma falha em uma asserção que abrangia a página inteira; após restringi-la ao resultado público, o responsável informou que a nova execução passou sem falhas. A saída completa dessa segunda execução não foi compartilhada.

O Amparo Rede recebeu uma primeira fatia demonstrativa: três modelos sintéticos fechados, submissão e moderação simuladas por estados predefinidos, com estado transitório no servidor associado à sessão. Não há texto livre, contato, cadastro real ou persistência. Build e testes deste incremento aguardam execução manual pelo responsável. Consulte [limites e rotas da Rede demonstrativa](docs/rede-demo.md).

O catálogo público agora inclui ponto de endereço do NUDEM geocodificado pelo serviço oficial SIURB/CADLOG, com fonte municipal e licença CC BY 4.0. A interface integra Leaflet/OpenStreetMap sob demanda, mantém a lista como alternativa e informa o envio do IP/origem ao provedor de tiles. Nenhum dado de localização da visitante é coletado. Em 19/12/2026, o responsável confirmou build .NET, 97 testes .NET, build Angular, 19 testes de frontend e conferiu o mapa renderizado no navegador. O build Angular avisa que Leaflet é CommonJS; não houve falha. A API e o health check da versão atual também foram conferidos pela URL HTTPS pública. Consulte [origem, precisão e limites do mapa](docs/catalogo-inicial.md#localizacao-publica-do-nudem) e [evidências de publicação](docs/deploy-amparo.md).

O formulário recebeu correção da orientação de município e ajustes de acessibilidade, com instruções associadas aos controles, status de seleção alterada, acesso por teclado ao resultado e preservação do foco durante a consulta. Os testes de regressão estão incluídos nos 17 testes aprovados na execução apresentada pelo responsável. A avaliação completa de acessibilidade permanece pendente.

Os templates de previsão do tempo, classes vazias e testes vazios foram substituídos pela implementação e pelos testes do catálogo. Consulte [o escopo, os contratos e as limitações do catálogo inicial](docs/catalogo-inicial.md).

DeployLab, Dockerfile e Compose permanecem preservados. A configuração de publicação atual continua direcionada ao laboratório, sem deploy do novo backend.

## Execução local

Requer SDK e runtime ASP.NET Core .NET 10. Conforme o AGENTS.md, os comandos abaixo são executados manualmente pelo responsável a partir da raiz do repositório.

```powershell
dotnet build Amparo.sln
dotnet test Amparo.sln --no-build
dotnet run --project src/backend/Amparo.Api/Amparo.Api.csproj --no-build --launch-profile http
```

Com a API em execução, verificar em outro terminal.

```powershell
$healthResponse = Invoke-WebRequest -Uri 'http://localhost:5164/health' -UseBasicParsing -TimeoutSec 10
if ($healthResponse.StatusCode -ne 200 -or $healthResponse.Content.Trim() -ne 'Healthy') {
    throw 'Resposta inesperada do endpoint /health.'
}
'GET /health validado com HTTP 200 e corpo Healthy.'
```

Encerrar a API com Ctrl+C no terminal que executou `dotnet run`. A execução HTTP acima é local. HTTPS e hospedagem ainda precisam de validação própria.

## Evidências da fundação

- O responsável informou que `dotnet build Amparo.sln` compilou com sucesso após conectar os projetos.
- A tentativa de build do Codex no sandbox falhou sem diagnóstico. A execução fora do sandbox foi recusada na aprovação.
- O responsável apresentou a execução de `dotnet test Amparo.sln --no-build`, com dois testes aprovados, zero falhas e zero ignorados.
- A imagem apresentada pelo responsável confirma a API iniciada em `http://localhost:5164` no ambiente Development.
- O responsável confirmou `GET http://localhost:5164/health` com HTTP 200 e corpo `Healthy`, usando `Invoke-WebRequest` com `-UseBasicParsing`.
- O perfil HTTP emitiu um aviso de porta HTTPS não determinada para redirecionamento. A validação local utiliza HTTP; HTTPS permanece pendente.
- Os dois testes executados na fundação eram exemplos vazios. Foram substituídos neste incremento por testes de catálogo e HTTP. O responsável apresentou build concluído em 12,1 segundos e execução de 42 testes, todos aprovados, sem falhas ou ignorados, em 5,5 segundos.
- O responsável apresentou a validação HTTP manual de `/api/institutions`, com lista pública vazia e `isSynthetic=false`, e de `/api/demo/institutions?categoryId=juridico`, com as instituições fictícias A e C, marcação demonstrativa e metadados de origem. Essa evidência não confirma a execução dos testes automatizados.

## Documentação e próximos passos

- [Especificação funcional e técnica](docs/amparo-especificacao-tecnica.html)
- [Proposta de negócio](docs/amparo-proposta-negocio.html)
- [Instruções do projeto](AGENTS.md)

O responsável validou a inclusão do NUDEM com `dotnet build Amparo.sln` concluído em 14,7 segundos, `dotnet test Amparo.sln --no-build` com 93 testes aprovados, zero falhas e zero ignorados, e build do frontend concluído em 3,605 segundos com 18 testes aprovados. Também apresentou `GET /api/institutions` com HTTP 200 e `nudem-rj` como único registro público, acompanhado de fonte, apoio jurídico presencial e aviso para confirmar condições. Um incremento posterior adicionou o endereço institucional público e um link opcional para pesquisá-lo no OpenStreetMap. Para esse incremento, o responsável apresentou novo build .NET em 17,5 segundos, 93 testes .NET aprovados, build Angular em 3,264 segundos e 18 testes de interface aprovados. Em 19/12/2026, validou o mapa sob demanda: build .NET em 4,7 segundos, 97 testes .NET aprovados, build Angular em 2,626 segundos e 19 testes de frontend aprovados. O navegador mostrou tiles, marcador e fontes; após remover a atribuição duplicada, o responsável repetiu build Angular em 2,626 segundos e os 19 testes em 2,92 segundos. O aviso CommonJS do Leaflet permaneceu sem impedir o build. Permanecem pendentes ampliação e confirmação operacional do catálogo, validação da Rede, Recomeço, revisão completa de acessibilidade e publicação.

A entrega ainda precisa da validação dos demais módulos P0, das fontes antes da publicação, da documentação oficial de submissão, da declaração consolidada de dependências e uso de IA, do pitch e da validação da hospedagem HostGator. A implementação contou com auxílio do Codex.
