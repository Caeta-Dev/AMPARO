# Frontend Angular

## Estado atual

O frontend foi gerado em `src/frontend` e o `package.json` contém Angular 22. Foram conferidas localmente as versões Node 26.15.0 e npm 11.21.3. Node 26 está na faixa compatível com Angular 22, conforme a [tabela oficial](https://angular.dev/reference/versions).

A instalação das dependências foi confirmada pelo responsável. A interface está implementada, com build de produção e 19 testes aprovados na execução mais recente apresentada pelo responsável, além da revisão parcial no navegador registrada abaixo. A conclusão da avaliação visual e de acessibilidade permanece pendente. Nenhuma dependência adicional foi instalada pelo Codex.

## Preparação

Os comandos de instalação abaixo ficam registrados para referência. A instalação já foi confirmada. Não repetir `ng new`. Em novas instalações com lockfile existente, utilizar `npm ci`.

```bash
cd src/frontend
NG_CLI_ANALYTICS=false npm install
```

`Set-Location` é um comando de PowerShell. No Git Bash, utilizar `cd`. Uma tentativa de `npm install` na raiz falhou por ausência de `package.json`; o manifesto está em `src/frontend`.

O comando original de geração, registrado para referência, usa PowerShell e pressupõe que `src/frontend` ainda não exista. Se aparecer erro de pasta existente, conferir seu conteúdo antes de repetir. Não utilizar a opção force.

```powershell
$env:NG_CLI_ANALYTICS = 'false'
npx --yes @angular/cli@22.0.0 new amparo --directory src/frontend --skip-git --commit=false --skip-install --package-manager npm --style css --routing --ssr=false --standalone --strict --defaults --interactive=false --ai-config none
Set-Location src/frontend
npm install
```

O CLI tem versão fixa no comando e gera os arquivos de configuração e testes compatíveis com essa versão. `--skip-git` impede inicialização de repositório e `--commit=false` impede commit automático. `--skip-install` separa geração de instalação. [Referência do comando ng new](https://angular.dev/cli/new).

O `package-lock.json` gerado pela instalação deve ser preservado para fixar a resolução das dependências. A revisão dos manifestos instalados identificou Angular 22.3.4, CLI/build 22.3.2, TypeScript 6.0.3, RxJS 7.8.2, tslib 2.9.1, Vitest 4.1.12, jsdom 28.1.0 e Prettier 3.10.3. As licenças declaradas das dependências diretas são MIT para Angular, CLI/build, Vitest, jsdom e Prettier, Apache-2.0 para TypeScript e RxJS, e 0BSD para tslib. Não foi realizada auditoria completa de dependências transitivas ou vulnerabilidades.

## Primeiro incremento da interface

Foi implementada uma SPA mobile-first, com fontes locais do sistema e sem bibliotecas visuais adicionais. A direção visual inicial usa fundo claro, tons de ameixa, tipografia serifada nos títulos e controles nativos. Essa apresentação ainda aguarda avaliação visual pelo responsável. A jornada usa controles fechados para município, categorias e modalidade, apresenta lista, alternativas de cobertura e lacunas e preserva a identificação de exemplos fictícios.

O modo público é o padrão. O modo demonstrativo exige seleção explícita e usa exclusivamente as rotas `/api/demo`. Trocar o modo limpa seleção e resultados e cancela requisições pendentes. O cliente também verifica a classificação sintética de envelopes, alternativas e instituições. Uma resposta incompatível produz erro e não é exibida.

As requisições usam rotas relativas `/api` e um proxy de desenvolvimento configurado para `http://localhost:5164`. O backend mantém sua configuração atual de CORS. O servidor Angular escuta em `127.0.0.1`. O proxy não registra payloads de consulta. Sua configuração não se aplica à publicação. [Proxy do servidor Angular](https://angular.dev/tools/cli/serve#proxying-to-a-backend-server).

Os estados implementados incluem carregamento, resultado vazio, falha de conexão e ausência de cobertura. As consultas têm timeout de 15 segundos e erros são apresentados sem reproduzir payloads ou detalhes técnicos. Alterar seleção invalida resultados anteriores e cancela consultas pendentes. As seleções ficam em memória, sem armazenamento no navegador ou URL. O resultado e a lista de instituições são derivados da API de cobertura, sem repetir a lógica de elegibilidade no frontend. A lista remove instituições repetidas entre alternativas.

Os canais 190 e 180 são apresentados com links telefônicos acionados exclusivamente pela visitante e link para a fonte oficial, consultada nesta preparação. A página do Ministério das Mulheres orienta acionar 190 em emergências e descreve o Ligue 180 para orientação e denúncias. [Fonte institucional](https://www.gov.br/mulheres/pt-br/ligue180). A aplicação não envia alertas, denúncias ou pedidos de socorro.

Não foram adicionados GPS, formulários de relato, texto livre, uploads, storage de consultas, analytics ou service worker. Analytics do CLI está desabilitado em `angular.json`. A página usa política de referrer `no-referrer`. Não há alegação de anonimato absoluto; a revisão dos logs da infraestrutura permanece pendente. O mapa Leaflet/OpenStreetMap foi integrado em incremento posterior, após adoção do ponto público do geocodificador municipal SIURB/CADLOG. Ele carrega sob demanda e a lista continua disponível como alternativa textual.

## Validação posterior

Foram preparados testes Vitest com HTTP simulado para estado público inicial, controles fechados, envio do formulário, modo demonstrativo, resultado público vazio quando o filtro não tem registros, invalidação de resultados, cancelamento de consulta, mistura sintética, falha de rede e recuperação de erro. O teste do NUDEM verifica a apresentação da instituição e o link da fonte oficial. O responsável apresentou uma nova execução com 18 testes aprovados, incluindo esse teste.

Na pasta `src/frontend`, executar manualmente os comandos abaixo no Git Bash.

```bash
npm run build
npm test -- --watch=false
```

Para executar a jornada completa, iniciar a API em um terminal, na raiz do repositório.

```bash
dotnet run --project src/backend/Amparo.Api/Amparo.Api.csproj --no-build --launch-profile http
```

Em outro terminal, na pasta `src/frontend`, executar o servidor Angular.

```bash
npm start
```

Abrir `http://127.0.0.1:4200`. O backend precisa estar em execução para carregar as opções e consultar cobertura.

Verificar manualmente o percurso abaixo.

1. No modo público, selecionar Rio de Janeiro e jurídico. O resultado deve apresentar o NUDEM, a fonte oficial e a orientação para confirmar condições. Com outra categoria sem registro, o resultado deve indicar lacuna sem afirmar inexistência real de serviço.
2. Trocar para demonstração e confirmar que a seleção anterior foi apagada.
3. Selecionar Rio de Janeiro, jurídico, psicossocial e qualificação. A primeira alternativa deve conter A+B, com três categorias cobertas e marcação fictícia. A lista de instituições compatíveis inclui também C, pois participa das demais alternativas.
4. Adicionar proteção e verificar a lacuna correspondente. Alterar seleção deve ocultar imediatamente o resultado anterior até nova consulta.
5. Selecionar modalidade remota com jurídico e qualificação. A primeira alternativa deve conter B+C.
6. Interromper a API e tentar consultar. A falha deve aparecer como erro, oferecendo nova tentativa pelo botão de consulta. Os canais oficiais permanecem visíveis.
7. Navegar usando Tab, Shift+Tab, espaço e Enter. Conferir foco, link para pular navegação, rótulos, mensagens de status e abertura das alternativas.
8. Conferir largura móvel, zoom de 200%, legibilidade, contraste e ausência de rolagem horizontal. A revisão parcial no navegador está registrada abaixo. Zoom de 200%, contraste medido e leitor de tela ainda não foram avaliados.

Este incremento implementa partes de RN-01, RN-02, RN-03, RN-07, RN-08, RN-12, RN-14 e RN-15 na interface. A verificação completa de acessibilidade continua pendente. A aplicação foi publicada na VPS HostGator; o responsável confirmou HTTPS e respostas HTTP 200 para `/health` e `/api/institutions`. Falta registrar capturas atuais do ambiente publicado como evidência de pitch. O código do backend, DeployLab e configuração de publicação não foram alterados neste incremento. Nenhuma operação de Git foi executada.

## Revisão parcial no navegador

O responsável iniciou a aplicação e autorizou a inspeção da aba local. O Codex verificou a interface em execução, usando somente cenários fictícios e controles da página.

- A demonstração com jurídico, psicossocial e qualificação retornou A+B na primeira alternativa, com três categorias cobertas, sete alternativas e três instituições distintas na lista.
- Alterar a seleção removeu o resultado anterior. Incluir proteção e consultar novamente mostrou cobertura de três entre quatro categorias, com proteção como lacuna.
- Trocar para o modo público limpou município, categorias e resultados. Na revisão anterior à inclusão do NUDEM, a consulta pública por jurídico apresentou zero alternativas e explicou a limitação do catálogo. Esse resultado histórico não descreve o seed atual.
- O cabeçalho e os canais oficiais foram inspecionados na largura padrão e em uma viewport de 390 por 844 pixels. Na largura estreita, a área útil e a largura do conteúdo mediram 375 pixels, sem rolagem horizontal nos estados inspecionados.
- Houve uma verificação pontual de foco por teclado entre links. Não equivale à validação de toda a jornada por teclado ou leitor de tela.
- A viewport foi restaurada e a aba foi deixada no modo público, com seleção e resultados limpos. Nenhum link telefônico foi acionado.

Na revisão inicial foi identificado que a mensagem abaixo dos filtros ainda pedia município depois da seleção. Esse problema foi corrigido no incremento de acessibilidade descrito a seguir.

Build e testes automatizados do frontend foram executados pelo responsável, com sucesso registrado abaixo. O Codex não executou esses comandos. Falha de rede, zoom de 200%, contraste medido e teste completo de acessibilidade permanecem sem verificação no navegador. A falha de rede está coberta nos testes HTTP simulados.

## Ajustes de acessibilidade no formulário

O incremento mantém a apresentação visual e o escopo da jornada, sem adicionar dependências. As mudanças seguem as orientações da WAI para [instruções de formulário](https://www.w3.org/WAI/tutorials/forms/instructions/) e [notificações acessíveis](https://www.w3.org/WAI/tutorials/forms/notifications/).

- A orientação considera o estado atual dos campos. Solicita município somente quando falta município e solicita pelo menos um tipo de apoio quando necessário. A seleção completa informa que a consulta pode ser realizada, com singular e plural legíveis.
- O município usa indicação visual de obrigatoriedade e atributo nativo `required`. As instruções estão associadas ao município, ao grupo de categorias e ao botão por `aria-describedby`. A modalidade tem uma descrição própria sobre compatibilidade com ofertas híbridas.
- A região de status permanece fora do contêiner marcado como ocupado. Ela informa consulta em andamento, conclusão e alteração de seleção que invalidou o resultado anterior. O aviso de seleção alterada também aparece visualmente, sem reutilizar resultados antigos.
- Um link após o botão permite alcançar o resultado por teclado. O destino tem `tabindex=-1` e nome derivado do título da seção. O foco não é deslocado automaticamente após a consulta.
- Durante uma consulta, o botão permanece focável, marcado com `aria-disabled=true`. A lógica existente impede envio duplicado. Isso evita remover o foco ao desabilitar temporariamente o botão. Quando faltam campos, a desabilitação nativa permanece e a instrução explica o que falta.
- Quantidades de opções, instituições e registros usam singular e plural, sem abreviações entre parênteses.

Foram adicionados testes de regressão para orientação contextual, associações dos campos, obrigatoriedade, acesso ao resultado, status de seleção alterada e preservação de foco sem envio duplicado. Esses cenários passaram na execução apresentada pelo responsável. O código alterado está em `app.ts`, `app.html`, `app.css` e `app.spec.ts`.

Na página local já iniciada pelo responsável, o Codex confirmou que selecionar Rio sem categoria pede apenas o tipo de apoio. Após selecionar jurídico, a orientação mudou para “1 tipo de apoio selecionado. Você já pode consultar.”. O link de resultado foi ativado com Enter e o foco passou para a seção de resultados. Alterar a seleção exibiu “Seleção alterada” na região de status e removeu o link do resultado anterior. Essas observações são verificações pontuais de navegador e não certificam conformidade WCAG nem substituem teste com leitor de tela.

Em 20/12/2026, o responsável confirmou `npm.cmd run build` concluído com sucesso e `npm.cmd test -- --watch=false` com 19 testes aprovados. O build emitiu somente o aviso de que Leaflet é CommonJS e pode causar optimization bailouts. O aviso de orçamento CSS não apareceu. O responsável também iniciou a aplicação local; o Codex confirmou no navegador a nota de privacidade, carregamento de catálogo e oportunidades e uma busca por Rio de Janeiro + Apoio jurídico, com cinco instituições e cobertura de uma categoria na primeira alternativa. O mapa não foi carregado nessa conferência. Zoom de 200%, contraste medido e leitor de tela permanecem sem avaliação.

## Evidências de build e testes

O responsável compartilhou a saída dos comandos após os ajustes de acessibilidade.

| Verificação | Resultado apresentado |
| --- | --- |
| `npm run build` | Bundle de produção gerado em 3,064 segundos, em `dist/amparo` |
| Bundle inicial | 264,12 kB brutos e estimativa de transferência de 72,21 kB |
| `npm test -- --watch=false` | Um arquivo de teste aprovado, com 17 testes aprovados, duração total de 2,42 segundos |
| Orientação de preenchimento | Regressão aprovada para município selecionado, campos ausentes e singular/plural |
| Acessibilidade do formulário | Associações de instruções, município obrigatório, acesso ao resultado e status aprovados nos testes |
| Foco e envio | Teste aprovado para preservação do foco durante consulta e bloqueio de envio duplicado |
| Isolamento e falhas | Testes aprovados para troca de modo, resposta incompatível, cancelamento, erro de rede e recuperação |

Os tempos descrevem somente essa execução local. Os testes usam HTTP simulado e DOM emulado, sem comprovar conformidade WCAG ou comportamento em todas as tecnologias assistivas. Teste com leitor de tela, zoom de 200%, contraste medido, verificação completa por teclado e publicação permanecem pendentes.

## Aviso de privacidade no início da jornada

Após o retorno de uma leitora, foi incluído antes do conteúdo principal um aviso visível: a consulta não pede cadastro, nome ou relato; o AMPARO não promete sigilo porque logs técnicos da hospedagem ainda não foram revisados e aparelho/rede podem registrar acessos; o mapa é opcional e o OpenStreetMap recebe IP e origem quando os tiles são carregados. O aviso não solicita nem coleta informações pessoais. A alteração aguarda build, testes e conferência visual do responsável.

## Acesso opcional ao mapa por endereço

Foi adicionado ao cartão público o endereço institucional publicado do NUDEM e o link “Pesquisar endereço no OpenStreetMap”. O link abre somente após a ação da pessoa, sem GPS, geocodificação automática ou envio de seleção ao provedor do mapa. A consulta externa recebe o endereço público da instituição e pode retornar resultados imprecisos. A lista e a fonte oficial continuam disponíveis. Em incremento posterior, foi incluído o ponto de endereço SIURB/CADLOG com fonte municipal; Leaflet 1.9.4 e tiles OSM são carregados após ação, com aviso de privacidade, atribuição e fallback para a lista. A coordenada representa o endereço interpolado, sem confirmar a entrada do edifício. Em 19/12/2026, o responsável confirmou 97 testes .NET e 19 testes de frontend, além dos builds dos dois lados. A captura do navegador mostrou o mapa carregado. Após remover a atribuição duplicada fora do mapa, o responsável repetiu build e testes Angular com sucesso. O build mantém aviso CommonJS do Leaflet.

## Mural Amparo Recomeço

O Recomeço agora consome `GET /api/opportunities`, alimentado por JSON versionado no backend. O catálogo separa editais com prazo de inscrição publicado de programas para consultar em próximas turmas. Cada cartão informa instituição, modalidade, público, requisitos, localidade, status, prazo, data de revisão e link oficial. Registros são omitidos se o prazo venceu ou se não foram revisados nos últimos 30 dias. O filtro por modalidade usa valores fechados. A inscrição ocorre exclusivamente no site da instituição; o AMPARO não recebe dados ou candidaturas.

A primeira carga real foi curada em 19/12/2026 com fontes oficiais: duas formações Fiocruz/Ministério das Cidades, a especialização UFRRJ/Ministério das Mulheres de público restrito e cursos FAETEC Realengo sem chamada de matrícula confirmada. Os cursos FAETEC são apresentados como “consulte próximas turmas”. As formações acadêmicas exigem graduação e estão identificadas como tal, sem sugerir que sejam cursos básicos. Veja os links e limites na [bibliografia de perguntas-projeto.md](perguntas-projeto.md#b13--formacoes-e-oportunidades-publicas).

O componente apresenta estado de carregamento, erro, vazio e filtro; links externos abrem em nova aba com `noopener noreferrer`. O teste frontend anterior do mural fictício foi substituído por teste de separação entre inscrições abertas e próximas turmas, filtragem e ausência de formulário de candidatura. Em 19/12/2026, o responsável confirmou `npm.cmd run build` e 19 testes Angular aprovados. O aviso CommonJS do Leaflet permanece sem impedir o build.

Após a inclusão do NUDEM e do acesso à fonte oficial, o responsável apresentou `npm run build` concluído em 3,605 segundos, com bundle inicial de 265,21 kB brutos e transferência estimada de 72,81 kB. Também apresentou `npm test -- --watch=false` com um arquivo e 18 testes aprovados, zero falhas, duração total de 5,82 segundos. Essa execução inclui o teste do recorte público. O Codex não executou esses comandos; a revisão no navegador registrada acima ocorreu antes deste incremento.
