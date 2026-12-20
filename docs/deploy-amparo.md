# Publicação do AMPARO na HostGator

## Estado em 19/12/2026

Aplicação publicada em https://amparo.143-95-2-226.sslip.io/ com certificado público e redirecionamento HTTP para HTTPS. O endereço temporário usa DNS de terceiros autorizado pelo responsável. Em 19/12/2026, as imagens atualizadas com o catálogo ampliado e a nova marca foram carregadas na VPS e validadas externamente.

## Evidências

- Responsável: builds .NET e Angular concluídos; 93 testes .NET e 19 testes de frontend aprovados.
- Responsável: build .NET em 4,7 segundos e 97 testes aprovados; build Angular em 2,626 segundos e 19 testes aprovados. Aviso CommonJS de Leaflet no build Angular, sem falha.
- Responsável: build .NET concluído em 3,0 segundos, sem avisos; 98 testes aprovados, zero falhas e zero ignorados. Frontend build concluído e 19 testes aprovados. As imagens `amparo-api:local` e `amparo-web:local` foram reconstruídas no Docker Desktop para `linux/amd64`.
- Responsável: backup das imagens anteriores salvo em `~/amparo-deploy/amparo-images-before-catalog-update.tar` (119 MiB); imagens novas carregadas a partir de `amparo-images-update.tar`; serviços `api` e `web` reiniciados e os três containers (`api`, `web`, `edge`) ficaram `Up`.
- Responsável: após atualização, `/health` respondeu HTTP 200 em HTTPS. `/api/institutions` respondeu com cinco registros públicos: NUDEM, CEAM/NEAP Chiquinha Gonzaga, CEAM/NEAP Tia Gaúcha, CIAM Márcia Lyra e CRMM Carminha Rosa. Todos têm fonte e endereço; somente NUDEM tem ponto geográfico municipal validado.
- Responsável: `amparo-mark.svg` respondeu HTTP 200 e o HTML publicado aponta o favicon SVG.
- Codex: verificação HTTPS da versão atual em 19/12/2026: `/health` retornou HTTP 200 e `Healthy`; `/api/institutions` retornou HTTP 200 com `nudem-rj`, `isSynthetic: false` e `publicLocation` com latitude `-22.907662638811`, longitude `-43.170380270002`, referência SIURB/CADLOG e licença CC BY 4.0.
- Responsável: screenshot local anterior ao último ajuste confirmou tiles, marcador, fonte da localização e aviso de privacidade. Após remover atribuição repetida abaixo do mapa, build e os 19 testes Angular foram executados novamente com sucesso. A tela em produção após esse ajuste não foi inspecionada visualmente.
- Responsável: imagens `amparo-api:local` e `amparo-web:local` construídas no Docker Desktop, ambas `linux/amd64`; Caddyfile validado com `Valid configuration`.
- Responsável: containers API e web validados no Windows e na VPS; `/health` retornou HTTP 200 com `Healthy`; `/api/institutions` retornou HTTP 200 com o NUDEM e `isSynthetic: false`.
- Responsável: conexão externa TCP 443 confirmada; Caddy registrou `certificate obtained successfully` pela Let's Encrypt em produção; curl HTTPS sem `-k` retornou HTTP/2 200.
- Codex, navegador: consulta pública Rio + jurídico retornou NUDEM; demonstração com jurídico, psicossocial e qualificação retornou 3/3 categorias e duas instituições na primeira alternativa. Troca de modo limpou seleção e resultados. Link para o resultado transferiu o foco à seção. Dados fictícios estavam identificados.
- Responsável: `nginx -t` aprovou a configuração do proxy HTTP e o reload foi executado. Em 19/12/2026, `curl -I http://amparo.143-95-2-226.sslip.io/health` retornou 308 com `Location: https://amparo.143-95-2-226.sslip.io/health`.
- Responsável: em 20/12/2026, reconstruiu localmente as imagens API e web para `linux/amd64`, salvou backup das imagens anteriores (119 MiB), transferiu e carregou as novas imagens na VPS e reiniciou `api` e `web`. Os três containers ficaram `Up`.
- Responsável: o Nginx da nova imagem web passou em `nginx -t`. Em HTTPS, `/health` respondeu HTTP 200; `Referrer-Policy` e `X-Content-Type-Options` apareceram uma vez cada.
- Responsável: `/api/opportunities` respondeu HTTP 200 com data de referência 20/12/2026, três inscrições com prazo e um programa para consultar em próximas turmas.
- A resposta de `/api/opportunities` ainda mostra duas linhas `Cache-Control` (`no-store,no-cache` e `no-store`) vindas da API e do proxy Nginx. Não impede a resposta; remover a duplicação fica como débito de cabeçalhos. A interface publicada ainda precisa de conferência visual após este deploy.

## Estrutura publicada

- VPS Ubuntu 22.04, arquitetura x86_64, cerca de 2 GiB de RAM; Docker 29.10.2 e Compose 5.8.1 informados pelo responsável.
- Stack `amparo` em `/home/caetano/amparo-deploy/compose.vps.yaml`, com serviços `api`, `web` e `edge`.
- API sem porta publicada; web acessível localmente em `127.0.0.1:18080`; Caddy publica TCP 443 no IP da VPS.
- Certificados e estado ACME persistidos nos volumes próprios do Caddy. Não remover esses volumes em atualizações.
- Stack `infra`: container `hackathon-nginx` mantém a porta 80. O arquivo `/opt/hackathon/infra/nginx/conf.d/amparo-redirect.conf` redireciona somente o hostname do AMPARO.
- Os arquivos raiz `Dockerfile`, `compose.prod.yaml` e o código DeployLab não foram alterados nesta etapa.
- Catálogo JSON embutido; sem banco de dados ou volume para consultas individuais. Frontend e API usam a mesma origem via `/api`.

## Arquivos do repositório

- `src/backend/Dockerfile.amparo` e `.dockerignore`: build e execução da API com usuário sem privilégios.
- `src/frontend/Dockerfile.amparo`, `.dockerignore` e `nginx.amparo.conf`: build Angular e proxy interno. Log de acesso do Nginx desativado.
- `deploy/amparo/compose.yaml`: build local das imagens.
- `deploy/amparo/compose.vps.yaml`: execução na VPS sem build.
- `deploy/amparo/Caddyfile`: HTTPS automático via validação ACME na porta 443.
- `deploy/amparo/nginx-http-redirect.conf`: configuração de referência para o redirecionamento HTTP instalado na stack infra.

## Firewall e persistência

O UFW permite 22022/tcp, 80/tcp e 443/tcp. O bloqueio inicial do HTTPS estava na cadeia `DOCKER-USER`, que permitia somente 80 antes de descartar conexões novas pela interface `ens3`.

O responsável acrescentou a permissão TCP para o destino original `143.95.2.226:443` em `/usr/local/sbin/docker-firewall.sh`. O script é chamado por `ExecStartPost` em `/etc/systemd/system/docker.service.d/firewall.conf`. Foi criada a cópia `docker-firewall.sh.before-amparo-https`.

A validação `bash -n` e a execução do script concluíram. A cadeia ativa contém conexões estabelecidas, permissões para 80 e 443 e, por último, DROP. A regra usa `iptables -C` antes de inserir. A persistência está configurada, mas não foi testada com reinício da VPS ou do Docker.

## Comandos de consulta na VPS

Executados manualmente pelo responsável:

```sh
sudo docker compose -f ~/amparo-deploy/compose.vps.yaml ps
curl -i --max-time 20 https://amparo.143-95-2-226.sslip.io/health
curl -I http://amparo.143-95-2-226.sslip.io/health
sudo iptables -S DOCKER-USER
```

## Preparação de novas imagens no Windows

Build, testes e execução continuam a cargo do responsável. Com Docker Desktop ativo em modo Linux, no Git Bash:

```sh
cd /c/Users/Caeta/Projetos/AMPARO
docker compose -f deploy/amparo/compose.yaml build api web
docker image inspect amparo-api:local amparo-web:local --format '{{.RepoTags}} {{.Os}}/{{.Architecture}}'
MSYS_NO_PATHCONV=1 docker compose -f deploy/amparo/compose.yaml run --rm --no-deps edge caddy validate --config /etc/caddy/Caddyfile
```

As imagens foram transferidas por SSH como arquivo tar fora do repositório e importadas com `docker load`. Não executar builds pesados na VPS de 2 GiB. Não registrar chaves, certificados privados, tokens ou caminhos de chaves no repositório. Novas publicações exigem autorização e preservação da versão anterior para rollback.

## Limitações e próximos passos

- O catálogo público de oportunidades do Recomeço e a redução de alternativas do motor foram implementados e validados localmente; ainda não estão publicados na VPS. O responsável confirmou build .NET e 101 testes aprovados, além de build Angular e 19 testes aprovados em 19/12/2026. Para publicar, reconstruir as imagens e seguir o procedimento abaixo mantendo backup e validação externa.
- Registrar o commit correspondente à publicação; Git continua sob controle do responsável.
- Persistência do firewall configurada, sem teste de reinício.
- Renovação automática do certificado configurada, sem ciclo de renovação observado.
- A validação de navegação não equivale a uma auditoria completa de acessibilidade, privacidade ou responsividade.
- `/health` confirma atividade da API, não disponibilidade de atendimento institucional.
- Os cabeçalhos `Referrer-Policy` e `X-Content-Type-Options` foram removidos da configuração Nginx do frontend para ficarem sob responsabilidade do Caddy. A VPS ainda precisa receber uma nova imagem web; até essa atualização, a resposta publicada pode continuar apresentando duplicatas.
- O DNS temporário depende de terceiros. Não declarar anonimato absoluto: hospedagem e infraestrutura externa precisam de revisão própria de logs.
- A publicação não representa submissão ao hackathon. Preservar a versão congelada após a primeira submissão, conforme o regulamento.
