# AMPARO — Instruções do projeto para o Codex

> Nenhuma mulher precisa enfrentar a violência sozinha.

## 1. Contexto e escopo

- Projeto individual do Hackathon de Natal Papo de Dev RJ 2026, tema Segurança Pública.
- Diretório local de referência: `C:\Users\Caeta\Projetos\AMPARO`.
- Nome provisório: AMPARO. Não renomear solução, projetos, branches ou repositório sem aprovação.
- Objetivo: conectar mulheres e sua rede de apoio a serviços institucionais de proteção, acolhimento, assistência e autonomia. Reduzir barreiras de acesso; não prometer redução comprovada de feminicídios.
- Fontes de requisitos: `amparo-especificacao-tecnica.html` (RN-01 a RN-16) e `amparo-proposta-negocio.html`; confirmar caminhos reais com o usuário. Regulamento: https://github.com/thaissacarvalho/hackaton-natal-papo-de-dev.
- Cidade-piloto: Rio de Janeiro. A entrega é um protótipo demonstrável, não um serviço oficial de emergência nem uma operação de atendimento real.
- Antes de implementar, leia o README, documentação, arquivos de configuração existentes e este guia. Se houver conflito entre requisitos, segurança, escopo ou regulamento, explique e peça decisão; não improvise.

## 2. Módulos e prioridades

| Módulo | Entrega |
|---|---|
| Amparo SOS | P0: canais oficiais 190 (perigo imediato) e 180 (orientação e denúncias); não despachar socorro. |
| Amparo Mapa | P0: mapa e lista de serviços institucionais públicos permitidos, filtros e fontes. |
| Motor de cobertura | P0: combina serviços por município, abrangência e categorias; mostra lacunas, sem aconselhamento individual de risco. |
| Amparo Rede | P0: cadastro e moderação exclusivamente em sandbox com modelos sintéticos predefinidos. |
| Amparo Recomeço | P0: mural fictício de oportunidades; sem candidatura real. |
| Amparo Inteligência | P1: indicadores agregados e cobertura do catálogo, após P0 funcional. |

Não ampliar o escopo sem aprovação. Priorizar uma jornada vertical completa antes de recursos acessórios. P2: parcerias reais, encaminhamentos e validação especializada, fora da competição.

## 3. Regras inegociáveis de segurança e privacidade

- **Nenhum dado pessoal real** no código, seed, formulário, arquivo, log, print, vídeo, teste, relatório ou demo. Mesmo conteúdo público que identifique pessoas está proibido pelo regulamento.
- Não cadastrar vítimas, agressores, CPFs, telefones pessoais, endereços residenciais, documentos, fotos ou relatos. Não permitir entrada livre nem upload de arquivos nos fluxos demonstrativos.
- Não coletar GPS, localização da usuária, histórico de busca, analytics, identificadores de dispositivo ou rastreadores. Usar município selecionado, categorias fechadas e estado transitório; não persistir necessidades individuais. Não alegar anonimato absoluto sem revisar proxy, hospedagem e prestadores externos.
- Não publicar abrigos sigilosos, localização de vítimas, residência ou posição de voluntários. Apenas dados autorizados de instituições com endereço público e fonte; excluir campos protegidos também da API, exports, logs e cache.
- Não permitir contato direto ou chat entre mulheres e desconhecidos. Apoiadores demonstrativos só entram na rede por aprovação simulada; voluntariado real exige supervisão institucional, validação e parceria formal.
- Não disparar alertas, mensagens, denúncias ou pedidos de socorro reais; não simular despacho como se tivesse ocorrido. Não oferecer rastreamento, diagnóstico individual, classificação de risco, conselhos coercitivos ou rotas garantidamente seguras.
- O fluxo público deve deixar claro que o Amparo é independente e, em perigo imediato, direcionar ao 190; 180 para orientação e denúncias. Verificar informações com https://www.gov.br/mulheres/pt-br/ligue180 antes de publicar.
- Respeitar autonomia da mulher: oferecer alternativas, não decidir por ela. Não prometer vagas ou atendimento disponível sem confirmação.
- Dados fictícios devem estar marcados em todas as superfícies e separados do catálogo público. O sandbox deve ser autorizado, isolado por sessão, sem acesso a casos reais e sem alterar a versão publicada.
- Evitar persistência no cliente, push e telemetria. Uma saída rápida, caso aprovada no futuro, não pode ser descrita como capaz de apagar histórico ou impedir monitoramento.
- Se um requisito ameaçar segurança física, privacidade ou regras do evento, bloquear sua execução e apresentar alternativa segura ao usuário.

## 4. Arquitetura e padrões de código

Arquitetura candidata a confirmar com o responsável: C# / ASP.NET Core .NET 10, Angular, SQLite + EF Core quando necessário, JSON versionado, Nginx/HTTPS, Docker Compose e GitHub Actions na HostGator. Não presumir disponibilidade da VPS antes de testar.

- Manter arquitetura simples: Domain (regras e invariantes), Application (casos de uso), Infrastructure/Persistence (persistência, catálogo e integrações), API (HTTP). Usar os nomes e a estrutura existentes, se já definidos.
- Domain sem dependência de infraestrutura, web ou UI. Controladores finos; regras no domínio/aplicação. Injeção de dependência e contratos explícitos.
- Usar DTOs restritos (lista de campos permitidos); não expor entidades persistidas diretamente. Validar enum/categorias, ids, limites e combinações no servidor. Não depender apenas da validação Angular.
- Preferir tipos claros, nomes consistentes, nullable annotations, async e CancellationToken para I/O. Evitar abstrações desnecessárias, duplicação e mudanças fora do escopo.
- Tratamento de erro consistente, sem stack traces, segredos, payloads de consulta ou detalhes sensíveis. Diferenciar entrada inválida, ausência de resultados, conflito e indisponibilidade.
- Autorização de cada ação administrativa no servidor; negar por padrão. Validar isolamento de sessão e transições do sandbox. Sem credenciais reais em variáveis de exemplo, código ou histórico.
- UI mobile-first, acessível por teclado, contraste/foco legíveis, navegação objetiva e alternativa textual/lista ao mapa. Não utilizar texto, ranking ou cores como indicação enganosa de perigo ou disponibilidade.
- Não instalar novas dependências, alterar serviços externos, executar migrações destrutivas ou publicar sem autorização quando houver efeitos fora do ambiente local. Fixar versões e verificar licença das dependências/dados.
- Não introduzir Redis, microsserviços, Kubernetes, autenticação de visitantes, IA em decisões críticas ou integrações reais de denúncia no MVP sem aprovação.

## 5. Motor de cobertura e catálogo

- Entrada: município, categorias de apoio e modalidade opcional, em valores fechados.
- Considerar somente serviços públicos elegíveis, fonte verificável, abrangência compatível e situação apropriada. Separar catálogo real e modo sintético; não recomendar registros suspensos ou cuja informação crítica esteja sem confirmação.
- Combinar até três instituições por cenário, calculando união das categorias (sem duplicatas) e lacunas. Ordenar por cobertura, menor quantidade de instituições e desempate estável.
- Não ranquear vítimas, bairros por perigo ou pessoas. Cobertura significa compatibilidade temática no catálogo, nunca disponibilidade de atendimento, segurança ou garantia de proteção.
- Expor fonte, data de consulta, recorte e estado de confirmação. Não inventar preenchimento ou converter dado ausente/erro em zero.
- Mostrar horário e disponibilidade somente quando conhecidos; caso contrário, indicar que devem ser confirmados no canal oficial.
- Registrar no Notion/repositório (se autorizado) origem, licença, critérios de seleção e transformação, sem informações de pessoas. Links externos devem ser conhecidos e validados; não aceitar URLs arbitrárias do visitante.

## 6. Workflow de desenvolvimento e Git

1. Entrar no diretório do projeto e verificar `git status --short`, branch atual, README, estrutura e mudanças existentes.
2. Informar plano pequeno e critérios de aceite, associando regras RN pertinentes. Não editar arquivos não relacionados.
3. Implementar verticalmente e adicionar testes junto à funcionalidade. Inspecionar o diff e evitar sobrescrever trabalho do usuário.
4. Rodar verificações aplicáveis, registrar saída real (sem segredos) e relatar falhas. Não declarar testes ou deploy como concluídos sem evidência.
5. Atualizar documentação e listar arquivos alterados, limitações, riscos e próximos passos.
6. Commit somente quando solicitado/autorizado; mensagens Conventional Commits. Não fazer push, merge, troca de branch, force-push, reset destrutivo, rebase de histórico compartilhado ou criação de PR sem autorização explícita. Nunca editar diretamente versão de submissão congelada.

Não assumir que o Codex conectado a uma máquina Linux/Cloud acessa o disco C: do Windows. Caso o repositório não esteja presente no ambiente ativo, informe o bloqueio e peça acesso ao caminho correto.

## 7. Quality Gate

- Comandos de build, testes e execução da aplicação, como `dotnet build`, `dotnet test` e `dotnet run`, devem ser fornecidos ao responsável para execução manual. O Codex pode preparar código, configuração e verificações, mas deve aguardar o resultado informado pelo responsável, sem executar esses comandos nem solicitar elevação para executá-los. Registrar a origem da evidência e distinguir resultados confirmados pelo responsável de verificações executadas pelo Codex.

Comandos candidatos (adaptar a estrutura encontrada; não inventar scripts ausentes):

```powershell
Set-Location 'C:\Users\Caeta\Projetos\AMPARO'
git status --short
dotnet build
dotnet test
# Na pasta frontend existente, após confirmar package.json e lockfile:
# npm ci
# npm run build
# npm test (conforme script configurado)
```

- xUnit: interseção/união, desempate, lacunas, suspensão, fontes ausentes, separação sintética e transições proibidas.
- Integração: parâmetros inválidos; autenticação/autorização do sandbox; isolamento de sessão; registro não publicado inacessível; rejeitar campos pessoais inesperados.
- UI: lista/mapa, resultado vazio, falha de mapa, marcação fictícia, responsividade e navegação por teclado.
- Segurança: revisar logs/armazenamento/segredos, fontes, conteúdo público autorizado e classificação sintética. Testar apenas aplicação e dados de demonstração próprios.
- Deployment: testar compilação, health check, HTTPS e acesso público à versão esperada; manter credenciais fora do repositório. Não executar build pesado na VPS sem avaliar recursos.
- Definition of Done: critério de aceite atendido; teste executado e resultado registrado; documentação atualizada; nenhum dado pessoal real/segredo; revisão de privacidade; limitações explicitadas. Se algo não foi testado, declarar.

## 8. Regras finais do hackathon

- Início em 16/12/2026. Projeto próprio anterior não pode ser submetido como entrega. Bibliotecas, templates e IA permitidos com declaração.
- HostGator obrigatória para site/aplicação. README com acesso, commit e execução; `docs/perguntas-projeto.md` com as quatro respostas, pitch e bibliografia. Pitch até 90s ou descritivo completo com prints; .env.example quando aplicável.
- Meta interna 21/12 às 14h (Brasília). Repositório oficial indicava 18h e e-mail 23h59; confirmar com organização, adotar 18h conservadoramente.
- Primeira submissão é definitiva. Preservar código, site, vídeo e materiais até 25/12, inclusive. Nunca modificar ou reenviar após primeiro envio.
- Critérios: criatividade 30%; impacto social 25%; escalabilidade social 20%; técnica 15%; documentação 10%. Não prometer nota, impacto real ou adesão de parceiros.
- Solicitar aprovação do responsável antes de mudar o MVP ou executar ações de produção. Manter a implementação individual conforme regulamento.
