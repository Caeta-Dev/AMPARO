# AMPARO — interface

SPA Angular 22 gerada com CLI 22.0.0. A instalação foi confirmada pelo responsável. A interface de SOS, seleção de apoio, lista e cobertura está implementada. O responsável apresentou build de produção concluído e 18 testes aprovados após a inclusão do primeiro registro público. Há revisão parcial no navegador registrada. A avaliação completa de acessibilidade e a publicação permanecem pendentes.

## Comandos

Executar manualmente nesta pasta, pelo Git Bash.

```bash
npm run build
npm test -- --watch=false
npm start
```

Abrir `http://127.0.0.1:4200`. A API precisa estar iniciada na porta 5164 para carregar as opções e consultar resultados.

Para iniciar a API em outro terminal, a partir da raiz do repositório, usar a compilação do backend já validada.

```bash
dotnet run --project src/backend/Amparo.Api/Amparo.Api.csproj --no-build --launch-profile http
```

O proxy de desenvolvimento encaminha `/api/**` à API local. Não é configuração de produção.

O modo público é o padrão e contém o NUDEM como primeiro registro institucional com fonte oficial, em apoio jurídico presencial. Para explorar combinações com modelos sintéticos, escolher Demonstração, Rio de Janeiro e as categorias desejadas. Todos os registros de demonstração são fictícios. O responsável confirmou o novo build de produção e 18 testes aprovados após a inclusão do NUDEM.

O endereço público institucional pode ser pesquisado no OpenStreetMap por link acionado pela pessoa. Não há mapa embutido, coordenadas fixadas ou geolocalização da visitante. O responsável apresentou build concluído e 18 testes aprovados após a inclusão do link.

O Amparo Recomeço consome `GET /api/opportunities` e mostra formações públicas com filtro de modalidade, requisitos, público, prazo, estado de inscrição e fonte oficial. Não recebe candidaturas. Registros com prazo vencido ou sem revisão recente são omitidos. Esta alteração ainda aguarda build e testes manuais do responsável.

## Dependências

Não foram adicionadas bibliotecas à instalação gerada pelo CLI. Preservar o `package-lock.json`. Em instalações posteriores, executar `npm ci`. Analytics do CLI está desabilitado em `angular.json`.

Consulte [a documentação do frontend](../../docs/frontend.md) para escopo, decisões visuais, licenças diretas revisadas, cenários de teste e limitações.
