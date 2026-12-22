# Amparo Rede — primeira fatia

Sandbox da Rede usa três modelos sintéticos fixos e sem campos livres. As submissões e decisões simuladas vivem em memória no processo da API e são associadas ao identificador de sessão do servidor. O cookie é HttpOnly, SameSite Strict, sem dados pessoais; expira após 20 minutos sem atividade. Um marcador técnico força a emissão e persistência do cookie da sessão. Nenhum dado é gravado em banco, arquivo ou armazenamento do navegador.

Rotas demonstrativas: `GET /api/demo/network`, `POST /api/demo/network/submissions` com somente `templateId`, e `POST /api/demo/network/submissions/{id}/decision` com somente `decision` (`Approved`, `Rejected` ou `Suspended`). A decisão só se aplica a registro pendente da mesma sessão. O limite atual é de três submissões por sessão. Dados sempre incluem `isSynthetic` e rótulo fictício.

**Ressalva da RN-09:** no MVP, a mesma sessão que submeteu o modelo também pode aprová-lo, rejeitá-lo ou suspendê-lo. Outra sessão não pode decidir o registro. Isso é uma simplificação deliberada da demonstração sintética, não uma fila com moderação independente e não atende à regra original de impedir autoaprovação. Não há apoiadores reais nem publicação externa.

O estado em memória desaparece quando o processo reinicia. Sessões expiradas podem continuar ocupando memória até reinício; esta primeira fatia é apropriada somente ao protótipo de baixo volume. Não há cadastro de apoiadores reais, contato, chat, localização, casos ou atendimento.

Validação manual apresentada pelo responsável em Windows PowerShell 5.1: duas `WebRequestSession` independentes foram criadas; uma submissão em A gerou estado `Pending`; a tentativa de aprová-la pela sessão B respondeu HTTP 409; a leitura seguinte mostrou o registro ainda `Pending` em A e nenhum registro em B. Isso confirma o isolamento entre as duas sessões nesse processo local.

Validação anterior, em 19/12/2026, após a correção do cookie: o responsável confirmou `dotnet build Amparo.sln` concluído em 2,5 s e `dotnet test Amparo.sln --no-build` com 93 aprovados, zero falhas e zero ignorados. Esse resultado foi substituído pela validação mais recente abaixo, que inclui os novos testes de integração. O primeiro `npm run build` no PowerShell foi bloqueado pela política local de scripts ao tentar carregar `npm.ps1`; usar `npm.cmd` evita alterar essa política.

O responsável também executou `npm.cmd test -- --watch=false`: 19 testes passaram, zero falhas, duração 2,34 s. O responsável então executou `npm.cmd run build`; Angular compilou em 2,610 s com bundle inicial bruto de 273,13 kB (transferência estimada 74,59 kB). O teste do frontend não inclui especificamente a Rede.

Foram acrescentados testes de integração para isolamento entre sessões, persistência do registro na sessão original, decisões fechadas, rejeição de transição repetida e recusa de campos extras/modelos desconhecidos. O responsável executou manualmente os comandos PowerShell `dotnet build Amparo.sln` e `dotnet test Amparo.sln --no-build`.

Validação informada pelo responsável após adicionar esses testes: `dotnet build Amparo.sln` concluído em 10,2 s; `dotnet test Amparo.sln --no-build` totalizou 96 testes aprovados, zero falhas e zero ignorados, em 6,1 s. A saída contém avisos de porta HTTPS não determinada nos testes de integração, sem falha. Os builds e 19 testes Angular aprovados foram informados antes da inclusão dos testes backend; o frontend não mudou desde então.

Em 19/12/2026, após o acabamento visual da Rede, o responsável informou `npm.cmd run build` concluído em 3,316 s e `npm.cmd test -- --watch=false` com 19 testes aprovados. O build apontou que `app.css` ultrapassou o aviso de orçamento de CSS do componente em 2,77 kB. Os estilos próprios da Rede foram movidos para `src/styles.css`, mantendo seletores prefixados; repetir build e testes frontend para confirmar a remoção do aviso e a renderização após a mudança.

Validação final informada pelo responsável após mover os estilos: `npm.cmd run build` concluiu em 2,494 s sem avisos de orçamento; bundle inicial de 277,93 kB (transferência estimada 75,47 kB). `npm.cmd test -- --watch=false` passou com 19 testes, zero falhas, em 2,27 s.

Após revisão visual do responsável, foi corrigida a cascata que mantinha o painel estreito (780 px) e removia seu preenchimento. A seção agora usa a largura do conteúdo, organiza título e ação no cabeçalho e deixa de mostrar “Abrir demonstração” depois de carregar a sessão. O novo layout responsivo aguarda build, testes frontend e conferência visual do responsável.

Validação informada pelo responsável após essa correção visual: `npm.cmd run build` concluiu em 2,487 s sem avisos de orçamento; bundle inicial de 279,42 kB (transferência estimada 75,86 kB). `npm.cmd test -- --watch=false` passou com 19 testes, zero falhas, em 2,31 s.
