# Motor de cobertura

Este incremento implementa a prévia de cobertura temática sobre o catálogo existente. O responsável confirmou build e testes automatizados sem falhas, além da consulta HTTP demonstrativa de cobertura total.

## Contrato

As rotas são `POST /api/coverage/preview` para o catálogo público e `POST /api/demo/coverage/preview` para os exemplos sintéticos. A escolha é determinada pela rota. Query parameters e campos para alternar catálogo são rejeitados.

O corpo aceita apenas os três campos abaixo, com Content-Type `application/json`.

```json
{
  "municipalityId": "3304557",
  "categoryIds": ["juridico", "psicossocial", "qualificacao"],
  "modality": null
}
```

Município e categorias devem existir nas opções fechadas do catálogo. A seleção contém de 1 a 32 entradas de categoria antes da normalização. Categorias repetidas são contadas uma única vez. Identificadores têm até 80 caracteres e o corpo HTTP tem limite de 4096 bytes, com profundidade JSON máxima de 8. Esses limites protegem o processamento da entrada sem restringir as cinco categorias atuais.

`modality` pode ser omitida ou nula, considerando todas as modalidades. Os valores aceitos são `InPerson`, `Remote` e `Hybrid`, com a capitalização indicada. A decisão inicial é considerar uma oferta híbrida compatível com seleção presencial ou remota. Seleção híbrida exige oferta híbrida. Município, categoria e modalidade precisam corresponder à mesma oferta.

Campos inesperados ou repetidos no objeto, parâmetros de consulta, JSON inválido, tipos incorretos e seleções desconhecidas recebem 400 com ProblemDetails genérico. Corpo acima do limite recebe 413. Content-Type incompatível recebe 415. Nenhum erro de validação reproduz o conteúdo enviado.

## Cálculo e ordenação

O motor reutiliza a elegibilidade do catálogo, incluindo publicação, confirmação, fonte, atualização e separação sintética. Verifica a abrangência de cada oferta, sem inferir atendimento a partir do município-sede.

Instituições sem interseção com as categorias selecionadas são descartadas. O cálculo enumera as combinações de uma, duas e três instituições distintas. Para cada combinação, calcula a união das categorias solicitadas efetivamente cobertas e as categorias que faltam. As ofertas retornadas são apenas as compatíveis com município, categorias e modalidade da consulta.

As alternativas são ordenadas por maior número de categorias cobertas, menor número de instituições e comparação ordinal dos identificadores ordenados. Para cada conjunto idêntico de categorias cobertas, o resultado mantém as combinações com o menor número de instituições e remove combinações maiores que não ampliam a cobertura. Empates mínimos continuam disponíveis. A ordem de entrada das instituições e das categorias não altera o resultado. Não há avaliação de risco ou ranking de mulheres ou bairros.

O algoritmo foi escolhido para o pequeno catálogo versionado do MVP. O número de combinações cresce de forma cúbica com o número de instituições elegíveis. Ampliação substancial do catálogo exige avaliar custo, limites de resultados e uma estratégia de busca antes de publicação. O resultado atual não é truncado silenciosamente.

## Resposta

O envelope informa `isSynthetic`, `demonstrationLabel`, `municipalityId`, `referenceDate`, `modality`, `requestedCategoryIds`, `requestedCount`, `coveredCategoryIds`, `missingCategoryIds`, `alternatives`, `criteria` e `notice`.

As categorias cobertas e lacunas do envelope correspondem à primeira alternativa da ordenação. Cada alternativa também informa suas próprias categorias cobertas e lacunas, `coveredCount`, classificação sintética e instituições com metadados de origem. Combinações redundantes não aumentam o total de opções; alternativas mínimas empatadas permanecem para que a pessoa possa comparar instituições.

Quando não há combinação, `alternatives` e `coveredCategoryIds` ficam vazios e todas as categorias solicitadas aparecem em `missingCategoryIds`. O catálogo público atual tem o NUDEM como primeiro registro, limitado a apoio jurídico presencial; outras categorias permanecem como lacunas neste recorte. Ausência no catálogo não comprova inexistência de serviços.

Se quatro categorias dependerem de quatro instituições diferentes, nenhuma alternativa cobre as quatro, pois cada alternativa contém no máximo três instituições. O resumo conserva a lacuna da primeira alternativa, mesmo que a união de todas as instituições do catálogo pudesse cobrir a seleção.

Nos exemplos existentes, A+B cobre jurídico, psicossocial e qualificação. A+C cobre jurídico e psicossocial, contando jurídico uma única vez. Proteção e assistência social continuam sem cobertura no seed fictício.

`referenceDate` é a data UTC do cálculo, não uma confirmação de disponibilidade. Cada fonte preserva sua data de consulta. Respostas sintéticas têm marcação explícita no envelope, alternativas e instituições.

## Privacidade e limites do incremento

A prévia é transitória. Não grava solicitações, preferências ou resultados no catálogo, em arquivos ou banco de dados. Usa POST e corpo JSON para evitar colocar as categorias selecionadas na URL. As respostas usam `Cache-Control: no-store`. Não foram adicionados logs de payloads, telemetria, geolocalização, cookies ou serviços externos.

O tratamento de entrada permite apenas valores fechados e não aceita relatos, contatos pessoais ou uploads. A revisão dos logs da hospedagem e do proxy permanece pendente antes do deploy. Não há promessa de anonimato absoluto.

O motor calcula compatibilidade temática no catálogo. Ele não confirma vagas, horários, disponibilidade, segurança ou proteção. A interface, o mapa, a validação de instituições reais e o sandbox administrativo permanecem fora deste incremento. DeployLab, Dockerfile, Compose e configuração de Git foram preservados.

## Testes e evidências de validação

Os testes unitários cobrem união sem duplicação, lacunas, combinações até três instituições, critérios de ordenação, estabilidade, seleção por abrangência e modalidade, elegibilidade, atualização, isolamento sintético, validação de entrada e cancelamento. Os testes HTTP cobrem ambas as rotas, metadados, marcação fictícia, seleção repetida, lacunas, modalidade, respostas 400/413/415 e preservação do catálogo após a prévia.

Esse conjunto atende ao incremento de RN-03, RN-06, RN-07, RN-08, RN-12 e RN-15 na API. O responsável informou que `dotnet build Amparo.sln` e `dotnet test Amparo.sln --no-build` passaram sem falhas. Não foram informados total de testes, testes ignorados ou duração desta execução. Os 42 testes anteriormente aprovados se referem ao catálogo inicial. O Codex não executou esses comandos.

O responsável apresentou a saída de `POST /api/demo/coverage/preview` para jurídico, psicossocial e qualificação no município-piloto. A primeira alternativa retornou as instituições A+B, as três categorias cobertas, `coveredCount=3` e nenhuma lacuna. Envelope da alternativa e instituições mantiveram a marcação fictícia, metadados de origem e aviso de demonstração. Essa evidência confirma o cenário manual de cobertura total, sem confirmar os demais cenários ou a execução dos testes automatizados.

Na revisão para reduzir alternativas repetidas, o responsável confirmou `dotnet build Amparo.sln` concluído em 2,5 segundos e `dotnet test Amparo.sln --no-build` com 99 testes aprovados, zero falhas e zero ignorados, em 3,9 segundos. Os testes de integração confirmam cinco alternativas no catálogo público atual, preservando as cinco instituições. O responsável também confirmou o build Angular e 19 testes de frontend aprovados; o build mantém apenas o aviso CommonJS do Leaflet. Essa redução está validada localmente e ainda não foi publicada.

Após encerrar qualquer instância anterior da API, o responsável deve executar na raiz do projeto.

```powershell
dotnet build Amparo.sln
dotnet test Amparo.sln --no-build
dotnet run --project src/backend/Amparo.Api/Amparo.Api.csproj --no-build --launch-profile http
```

Com a API iniciada, testar em outro terminal PowerShell.

```powershell
$coverageBody = @{
    municipalityId = '3304557'
    categoryIds = @('juridico', 'psicossocial', 'qualificacao')
} | ConvertTo-Json

$preview = Invoke-RestMethod -Uri 'http://localhost:5164/api/demo/coverage/preview' -Method Post -ContentType 'application/json' -Body $coverageBody
$preview.alternatives[0] | ConvertTo-Json -Depth 10

$publicPreview = Invoke-RestMethod -Uri 'http://localhost:5164/api/coverage/preview' -Method Post -ContentType 'application/json' -Body $coverageBody
$publicPreview | ConvertTo-Json -Depth 10
```

A primeira alternativa demonstrativa deve conter A+B e `coveredCount=3`, sem lacunas. A prévia pública, enquanto a fonte do NUDEM estiver no prazo de revisão, deve apresentar o NUDEM cobrindo jurídico e manter psicossocial e qualificação como lacunas.
