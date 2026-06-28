# Casos de Uso — Plataforma Musical

## 1. Objetivo

Este documento define os atores e os principais casos de uso da Plataforma Musical. A aplicação permitirá consultar um catálogo de bandas, álbuns e músicas, criar uma conta, realizar login, contratar um plano de assinatura, favoritar conteúdos e organizar músicas em listas de reprodução.

## 2. Atores

### 2.1 Visitante

Representa uma pessoa que acessa a aplicação sem possuir uma sessão autenticada.

O visitante poderá:

* visualizar a página inicial;
* consultar bandas;
* consultar álbuns;
* consultar músicas;
* pesquisar bandas e músicas;
* criar uma conta;
* realizar login.

### 2.2 Usuário autenticado

Representa uma pessoa cadastrada que realizou login na aplicação.

O usuário autenticado poderá:

* acessar as funcionalidades públicas;
* consultar os planos disponíveis;
* escolher um plano;
* solicitar a autorização do pagamento;
* consultar sua assinatura;
* favoritar e desfavoritar músicas;
* consultar suas músicas favoritas;
* favoritar e desfavoritar bandas;
* consultar suas bandas favoritas;
* criar listas de reprodução;
* visualizar suas listas de reprodução;
* adicionar músicas a uma lista;
* remover músicas de uma lista;
* excluir uma lista;
* realizar logout.

### 2.3 Gateway de pagamento simulado

Representa o serviço responsável por simular a autorização do pagamento de uma assinatura.

O gateway receberá:

* o nome do usuário;
* o plano escolhido;
* o valor do plano.

O gateway devolverá um resultado informando se o pagamento foi aprovado ou negado.

## 3. Mapa dos casos de uso

| Código | Caso de uso                       | Ator principal                         |
| ------ | --------------------------------- | -------------------------------------- |
| UC01   | Cadastrar usuário                 | Visitante                              |
| UC02   | Realizar login                    | Visitante                              |
| UC03   | Realizar logout                   | Usuário autenticado                    |
| UC04   | Visualizar bandas                 | Visitante                              |
| UC05   | Visualizar detalhes de uma banda  | Visitante                              |
| UC06   | Visualizar álbuns                 | Visitante                              |
| UC07   | Visualizar detalhes de um álbum   | Visitante                              |
| UC08   | Visualizar músicas                | Visitante                              |
| UC09   | Pesquisar bandas e músicas        | Visitante                              |
| UC10   | Visualizar planos                 | Usuário autenticado                    |
| UC11   | Escolher plano de assinatura      | Usuário autenticado                    |
| UC12   | Autorizar pagamento da assinatura | Usuário autenticado e gateway simulado |
| UC13   | Consultar assinatura              | Usuário autenticado                    |
| UC14   | Favoritar música                  | Usuário autenticado                    |
| UC15   | Desfavoritar música               | Usuário autenticado                    |
| UC16   | Visualizar músicas favoritas      | Usuário autenticado                    |
| UC17   | Favoritar banda                   | Usuário autenticado                    |
| UC18   | Desfavoritar banda                | Usuário autenticado                    |
| UC19   | Visualizar bandas favoritas       | Usuário autenticado                    |
| UC20   | Criar lista de reprodução         | Usuário autenticado                    |
| UC21   | Visualizar listas de reprodução   | Usuário autenticado                    |
| UC22   | Visualizar detalhes de uma lista  | Usuário autenticado                    |
| UC23   | Adicionar música à lista          | Usuário autenticado                    |
| UC24   | Remover música da lista           | Usuário autenticado                    |
| UC25   | Excluir lista de reprodução       | Usuário autenticado                    |

## 4. Regras gerais

1. Somente usuários autenticados poderão contratar planos, favoritar conteúdos e gerenciar listas de reprodução.
2. Cada endereço de e-mail poderá pertencer a somente um usuário.
3. O login será simplificado e utilizará sessão.
4. Uma música não poderá ser adicionada duas vezes aos favoritos do mesmo usuário.
5. Uma banda não poderá ser adicionada duas vezes aos favoritos do mesmo usuário.
6. Uma música não poderá aparecer duas vezes na mesma lista de reprodução.
7. O usuário somente poderá alterar e excluir suas próprias listas.
8. Uma assinatura somente será ativada quando o gateway simulado aprovar o pagamento.
9. Um pagamento negado não ativará a assinatura.
10. O botão de reprodução será apenas visual e não executará o arquivo de áudio.
11. Os arquivos de áudio não serão armazenados no banco de dados.
12. O banco armazenará somente os dados e o caminho relacionado ao arquivo de cada música.

## 5. Estrutura utilizada no detalhamento

Os casos de uso principais serão descritos utilizando:

* **Objetivo:** resultado esperado da funcionalidade;
* **Ator principal:** responsável por iniciar o fluxo;
* **Pré-condições:** condições necessárias antes da execução;
* **Entradas:** informações fornecidas ao sistema;
* **Fluxo principal:** sequência esperada quando não ocorrem erros;
* **Fluxos alternativos:** situações de validação, erro ou resultado diferente;
* **Pós-condições:** estado do sistema após a conclusão.

---

## 6. UC01 — Cadastrar usuário

### Objetivo

Permitir que um visitante crie uma conta na Plataforma Musical.

### Ator principal

Visitante.

### Pré-condições

* O visitante não precisa estar autenticado.
* O endereço de e-mail informado não pode estar cadastrado.

### Entradas

* nome;
* endereço de e-mail;
* senha;
* confirmação da senha.

### Fluxo principal

1. O visitante acessa a página de cadastro.
2. O sistema apresenta o formulário de criação de conta.
3. O visitante informa seu nome, e-mail, senha e confirmação da senha.
4. O sistema valida os dados informados.
5. O sistema verifica se o endereço de e-mail já está cadastrado.
6. O sistema cria o usuário.
7. O sistema informa que a conta foi criada com sucesso.
8. O visitante é direcionado para a página de login.

### Fluxos alternativos

#### Dados obrigatórios não informados

1. O visitante envia o formulário sem preencher um ou mais campos obrigatórios.
2. O sistema não realiza o cadastro.
3. O sistema apresenta mensagens indicando os campos que precisam ser preenchidos.

#### E-mail inválido

1. O visitante informa um endereço de e-mail em formato inválido.
2. O sistema não realiza o cadastro.
3. O sistema informa que o endereço de e-mail é inválido.

#### E-mail já cadastrado

1. O sistema identifica que o endereço de e-mail já pertence a outro usuário.
2. O cadastro não é realizado.
3. O sistema informa que já existe uma conta utilizando o e-mail informado.

#### Senhas diferentes

1. A senha e a confirmação da senha possuem valores diferentes.
2. O cadastro não é realizado.
3. O sistema informa que as senhas precisam ser iguais.

### Pós-condições

* Um novo usuário é armazenado no banco de dados.
* O e-mail do usuário não poderá ser utilizado em outro cadastro.
* O usuário ainda precisará realizar login para acessar as funcionalidades privadas.

---

## 7. UC02 — Realizar login

### Objetivo

Identificar um usuário cadastrado e criar uma sessão autenticada.

### Ator principal

Visitante.

### Pré-condições

* O usuário deve possuir uma conta cadastrada.
* O visitante não deve possuir uma sessão autenticada ativa.

### Entradas

* endereço de e-mail;
* senha.

### Fluxo principal

1. O visitante acessa a página de login.
2. O sistema apresenta o formulário de autenticação.
3. O visitante informa o e-mail e a senha.
4. O sistema localiza o usuário pelo endereço de e-mail.
5. O sistema verifica os dados informados.
6. O sistema cria uma sessão para o usuário.
7. O sistema armazena na sessão o identificador e o nome do usuário.
8. O usuário é direcionado para a página inicial.
9. O menu passa a apresentar as opções disponíveis para usuários autenticados.

### Fluxos alternativos

#### Usuário não encontrado

1. O sistema não localiza uma conta com o e-mail informado.
2. A sessão não é criada.
3. O sistema apresenta uma mensagem informando que o e-mail ou a senha são inválidos.

#### Senha inválida

1. O sistema localiza o usuário, mas a senha informada não corresponde à senha cadastrada.
2. A sessão não é criada.
3. O sistema apresenta uma mensagem informando que o e-mail ou a senha são inválidos.

#### Dados não informados

1. O visitante deixa o e-mail ou a senha em branco.
2. O formulário não é processado.
3. O sistema apresenta uma mensagem de validação.

### Pós-condições

* Uma sessão autenticada é criada.
* O sistema consegue identificar o usuário atual.
* O usuário poderá acessar assinatura, favoritos e listas de reprodução.

---

## 8. UC03 — Realizar logout

### Objetivo

Encerrar a sessão do usuário autenticado.

### Ator principal

Usuário autenticado.

### Pré-condições

* Deve existir uma sessão autenticada ativa.

### Entradas

Não existem entradas obrigatórias.

### Fluxo principal

1. O usuário seleciona a opção de logout.
2. O sistema encerra a sessão atual.
3. Os dados do usuário são removidos da sessão.
4. O usuário é direcionado para a página inicial.
5. O menu volta a apresentar somente as opções públicas.

### Fluxos alternativos

#### Sessão já encerrada

1. O sistema não encontra uma sessão autenticada.
2. O usuário é direcionado para a página inicial.

### Pós-condições

* O usuário deixa de estar autenticado.
* As páginas privadas deixam de estar disponíveis.

---

## 9. UC09 — Pesquisar bandas e músicas

### Objetivo

Permitir que visitantes e usuários autenticados encontrem bandas e músicas pelo campo de pesquisa do site.

### Ator principal

Visitante ou usuário autenticado.

### Pré-condições

* O catálogo deve possuir bandas e músicas cadastradas.

### Entradas

* termo de pesquisa.

### Fluxo principal

1. O usuário localiza o campo de pesquisa no cabeçalho do site.
2. O usuário informa um termo.
3. O usuário seleciona a opção de buscar.
4. O frontend envia o termo para a Web API.
5. A API consulta bandas cujos nomes correspondam ao termo informado.
6. A API consulta músicas cujos títulos correspondam ao termo informado.
7. A API devolve os resultados encontrados.
8. O sistema apresenta os resultados separados entre bandas e músicas.

### Fluxos alternativos

#### Termo vazio

1. O usuário tenta pesquisar sem informar um termo.
2. O sistema não realiza a consulta.
3. O sistema solicita que seja informado um termo de pesquisa.

#### Nenhum resultado encontrado

1. A API não encontra bandas nem músicas correspondentes.
2. O sistema apresenta uma mensagem informando que nenhum resultado foi encontrado.

#### Apenas bandas encontradas

1. A API encontra bandas, mas não encontra músicas.
2. O sistema apresenta somente a seção de bandas encontradas.

#### Apenas músicas encontradas

1. A API encontra músicas, mas não encontra bandas.
2. O sistema apresenta somente a seção de músicas encontradas.

### Requisitos de desempenho

* A consulta deve ser executada diretamente no banco de dados.
* Consultas somente para leitura deverão utilizar `AsNoTracking()`.
* Os campos utilizados na pesquisa deverão possuir índices quando apropriado.
* A busca deverá retornar somente a quantidade necessária de registros.
* A consulta deverá ser assíncrona.
* Não deverão ser carregadas todas as músicas e bandas para depois filtrá-las em memória.

### Pós-condições

* Nenhum dado é alterado.
* O usuário recebe os resultados relacionados ao termo pesquisado.

---

## 10. UC10 — Visualizar planos

### Objetivo

Apresentar ao usuário autenticado os planos de assinatura disponíveis.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* Devem existir planos ativos cadastrados.

### Entradas

Não existem entradas obrigatórias.

### Fluxo principal

1. O usuário acessa a página de planos.
2. O frontend solicita os planos ativos à Web API.
3. A API consulta os planos disponíveis.
4. A API retorna os planos encontrados.
5. O sistema apresenta nome, descrição, valor e demais características de cada plano.
6. O usuário poderá selecionar um plano.

### Fluxos alternativos

#### Usuário não autenticado

1. Um visitante tenta acessar a página de planos.
2. O sistema impede o acesso à contratação.
3. O visitante é direcionado para a página de login.

#### Nenhum plano disponível

1. A API não encontra planos ativos.
2. O sistema informa que não existem planos disponíveis naquele momento.

### Pós-condições

* Nenhum plano é contratado somente pela visualização.
* O usuário poderá iniciar o processo de escolha de um plano.

---

## 11. UC11 — Escolher plano de assinatura

### Objetivo

Permitir que o usuário selecione o plano que deseja contratar.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* O plano deve existir.
* O plano deve estar ativo.

### Entradas

* identificador do plano escolhido.

### Fluxo principal

1. O usuário acessa a página de planos.
2. O usuário seleciona um plano.
3. O frontend envia o identificador do plano para a Web API.
4. A API identifica o usuário atual.
5. A API consulta o plano escolhido.
6. O sistema apresenta uma confirmação contendo:

   * nome do usuário;
   * nome do plano;
   * valor do plano.
7. O usuário confirma que deseja continuar.
8. O sistema inicia o caso de uso de autorização do pagamento.

### Fluxos alternativos

#### Plano não encontrado

1. A API não localiza o plano informado.
2. O processo não continua.
3. O sistema informa que o plano não foi encontrado.

#### Plano inativo

1. A API identifica que o plano não está disponível para contratação.
2. O processo não continua.
3. O sistema informa que o plano não pode ser contratado.

#### Usuário cancela

1. O usuário não confirma a contratação.
2. Nenhuma transação é criada.
3. Nenhuma assinatura é ativada.
4. O usuário retorna para a listagem de planos.

### Pós-condições

* Quando confirmado, o plano selecionado fica disponível para a solicitação de autorização.
* A assinatura ainda não estará ativa antes da aprovação do pagamento.

---

## 12. UC12 — Autorizar pagamento da assinatura

### Objetivo

Simular o envio dos dados da assinatura para um gateway de pagamento, que poderá aprovar ou negar a solicitação.

### Atores

* usuário autenticado;
* gateway de pagamento simulado.

### Pré-condições

* O usuário deve estar autenticado.
* O usuário deve ter escolhido um plano válido e ativo.
* O processo de contratação deve ter sido confirmado.

### Entradas enviadas ao gateway

* nome do usuário;
* nome do plano;
* valor do plano.

### Fluxo principal — pagamento aprovado

1. O sistema cria uma solicitação de autorização.
2. A solicitação recebe o nome do usuário.
3. A solicitação recebe o nome do plano.
4. A solicitação recebe o valor do plano.
5. O serviço da aplicação envia os dados ao gateway simulado.
6. O gateway processa a solicitação.
7. O gateway devolve um resultado de aprovação.
8. O sistema registra a transação como aprovada.
9. O sistema cria ou atualiza a assinatura do usuário.
10. A assinatura recebe a situação ativa.
11. O sistema apresenta a confirmação da contratação.

### Fluxo alternativo — pagamento negado

1. O sistema envia a solicitação ao gateway simulado.
2. O gateway devolve um resultado de negação.
3. O sistema registra a transação como negada.
4. A assinatura não é ativada.
5. O sistema apresenta uma mensagem informando que o pagamento não foi autorizado.

### Fluxos alternativos adicionais

#### Usuário não encontrado

1. O sistema não consegue localizar o usuário relacionado à solicitação.
2. O gateway não é acionado.
3. A transação não é criada.
4. O sistema informa que não foi possível identificar o usuário.

#### Plano não encontrado

1. O sistema não localiza o plano selecionado.
2. O gateway não é acionado.
3. O sistema informa que o plano não está disponível.

#### Valor inválido

1. O valor do plano é menor ou igual a zero.
2. O gateway não é acionado.
3. O sistema informa que a solicitação possui um valor inválido.

#### Falha durante a simulação

1. O gateway simulado apresenta uma falha inesperada.
2. A assinatura não é ativada.
3. O sistema informa que não foi possível processar a autorização.

### Regras

1. A assinatura somente poderá ser ativada após um resultado de aprovação.
2. Uma transação negada deverá permanecer registrada para demonstrar a tentativa.
3. O resultado deverá possuir uma mensagem explicativa.
4. Uma aprovação poderá possuir um código de autorização simulado.
5. O sistema deverá permitir demonstrar pagamentos aprovados e negados de maneira previsível.
6. A regra exata utilizada pelo gateway para aprovar ou negar será definida durante a implementação do serviço simulado.

### Pós-condições em caso de aprovação

* A transação fica registrada como aprovada.
* A assinatura fica ativa.
* O usuário passa a possuir o plano escolhido.

### Pós-condições em caso de negação

* A transação fica registrada como negada.
* A assinatura não fica ativa.
* O usuário poderá realizar uma nova tentativa.

---

## 13. UC13 — Consultar assinatura

### Objetivo

Permitir que o usuário consulte a situação de sua assinatura.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.

### Entradas

Não existem entradas obrigatórias.

### Fluxo principal

1. O usuário acessa a página “Minha assinatura”.
2. O frontend solicita os dados da assinatura à Web API.
3. A API identifica o usuário atual.
4. A API consulta a assinatura do usuário.
5. A API retorna os dados encontrados.
6. O sistema apresenta:

   * nome do plano;
   * valor;
   * situação da assinatura;
   * data de início;
   * informações da última transação relacionada.

### Fluxos alternativos

#### Usuário sem assinatura

1. A API não encontra uma assinatura para o usuário.
2. O sistema informa que o usuário ainda não possui um plano ativo.
3. O sistema apresenta uma opção para visualizar os planos disponíveis.

#### Último pagamento negado

1. O sistema encontra uma tentativa de pagamento negada.
2. A assinatura permanece inativa.
3. O sistema apresenta a situação da tentativa e uma opção para realizar uma nova contratação.

### Pós-condições

* Nenhum dado é alterado.
* O usuário recebe informações atualizadas sobre sua assinatura.

## 14. UC14 — Favoritar música

### Objetivo

Permitir que o usuário autenticado adicione uma música à sua coleção de músicas favoritas.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* A música deve existir no catálogo.
* A música ainda não deve estar entre as favoritas do usuário.

### Entradas

* identificador da música;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário acessa uma página que apresenta uma música.
2. O usuário seleciona a opção de favoritar.
3. O frontend identifica o usuário atual por meio da sessão.
4. O frontend envia para a Web API o identificador do usuário e o identificador da música.
5. A API verifica se o usuário existe.
6. A API verifica se a música existe.
7. A API verifica se a música já está entre as favoritas do usuário.
8. O sistema registra a música como favorita.
9. O sistema apresenta uma mensagem de confirmação.
10. O botão relacionado à música passa a indicar que ela está favoritada.

### Fluxos alternativos

#### Usuário não autenticado

1. Um visitante tenta favoritar uma música.
2. O sistema não realiza a operação.
3. O visitante é direcionado para a página de login.

#### Música não encontrada

1. A API não localiza a música informada.
2. Nenhum favorito é criado.
3. O sistema informa que a música não foi encontrada.

#### Música já favoritada

1. A API identifica que a música já está entre as favoritas do usuário.
2. Um novo registro não é criado.
3. O sistema informa que a música já está favoritada.

### Pós-condições

* A música passa a aparecer na seção de músicas favoritas do usuário.
* Outros usuários não são afetados.

---

## 15. UC15 — Desfavoritar música

### Objetivo

Permitir que o usuário remova uma música de sua coleção de favoritas.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* A música deve estar entre as favoritas do usuário.

### Entradas

* identificador da música;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário localiza uma música que está marcada como favorita.
2. O usuário seleciona a opção de desfavoritar.
3. O frontend envia os identificadores do usuário e da música para a Web API.
4. A API localiza o registro de favorito.
5. O sistema remove o registro.
6. O sistema apresenta uma mensagem de confirmação.
7. O botão da música volta a apresentar a opção de favoritar.

### Fluxos alternativos

#### Favorito não encontrado

1. A API não encontra a música entre as favoritas do usuário.
2. Nenhuma alteração é realizada.
3. O sistema informa que a música não estava favoritada.

#### Música não encontrada

1. A música informada não existe.
2. Nenhuma alteração é realizada.
3. O sistema informa que a música não foi encontrada.

### Pós-condições

* A música deixa de aparecer na seção de músicas favoritas do usuário.
* A música continua existindo normalmente no catálogo.

---

## 16. UC16 — Visualizar músicas favoritas

### Objetivo

Permitir que o usuário consulte todas as músicas que marcou como favoritas.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.

### Entradas

* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário acessa a página “Músicas favoritas”.
2. O frontend identifica o usuário atual.
3. O frontend solicita à Web API as músicas favoritas daquele usuário.
4. A API consulta os favoritos no banco de dados.
5. A API retorna os dados das músicas encontradas.
6. O sistema apresenta cada música com:

   * título;
   * álbum;
   * banda;
   * capa;
   * botão visual de reprodução;
   * opção para remover dos favoritos.

### Fluxos alternativos

#### Nenhuma música favoritada

1. A API não encontra músicas favoritas para o usuário.
2. O sistema apresenta uma mensagem informando que a coleção está vazia.
3. O sistema apresenta uma opção para acessar o catálogo.

#### Usuário não autenticado

1. Um visitante tenta acessar a página de favoritas.
2. O sistema impede o acesso.
3. O visitante é direcionado para a página de login.

### Pós-condições

* Nenhum dado é alterado.
* Somente as músicas favoritas do usuário atual são apresentadas.

---

## 17. UC17 — Favoritar banda

### Objetivo

Permitir que o usuário adicione uma banda à sua coleção de bandas favoritas.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* A banda deve existir.
* A banda ainda não deve estar entre as favoritas do usuário.

### Entradas

* identificador da banda;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário acessa uma página que apresenta uma banda.
2. O usuário seleciona a opção de favoritar.
3. O frontend envia os identificadores do usuário e da banda para a Web API.
4. A API verifica se o usuário existe.
5. A API verifica se a banda existe.
6. A API verifica se a banda já está favoritada.
7. O sistema registra a banda como favorita.
8. O sistema apresenta uma mensagem de confirmação.
9. O botão passa a indicar que a banda está favoritada.

### Fluxos alternativos

#### Banda não encontrada

1. A API não localiza a banda.
2. Nenhum registro é criado.
3. O sistema informa que a banda não foi encontrada.

#### Banda já favoritada

1. A API identifica que a banda já está favoritada.
2. Um novo registro não é criado.
3. O sistema informa que a banda já está entre as favoritas.

#### Usuário não autenticado

1. Um visitante tenta favoritar uma banda.
2. O sistema não realiza a operação.
3. O visitante é direcionado para o login.

### Pós-condições

* A banda passa a aparecer na seção de bandas favoritas do usuário.

---

## 18. UC18 — Desfavoritar banda

### Objetivo

Permitir que o usuário remova uma banda de sua coleção de favoritas.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* A banda deve estar entre as favoritas do usuário.

### Entradas

* identificador da banda;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário localiza uma banda que está marcada como favorita.
2. O usuário seleciona a opção de desfavoritar.
3. O frontend envia a solicitação para a Web API.
4. A API localiza o registro correspondente.
5. O sistema remove o registro.
6. O sistema apresenta uma mensagem de confirmação.
7. O botão da banda volta a apresentar a opção de favoritar.

### Fluxos alternativos

#### Favorito não encontrado

1. A API não encontra a banda entre as favoritas do usuário.
2. Nenhuma alteração é realizada.
3. O sistema informa que a banda não estava favoritada.

#### Banda não encontrada

1. A banda informada não existe.
2. Nenhuma alteração é realizada.
3. O sistema informa que a banda não foi encontrada.

### Pós-condições

* A banda deixa de aparecer entre as favoritas do usuário.
* A banda continua disponível no catálogo.

---

## 19. UC19 — Visualizar bandas favoritas

### Objetivo

Permitir que o usuário consulte todas as bandas que marcou como favoritas.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.

### Entradas

* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário acessa a página “Bandas favoritas”.
2. O frontend solicita à API as bandas favoritas do usuário.
3. A API consulta os registros no banco de dados.
4. A API retorna as bandas encontradas.
5. O sistema apresenta:

   * nome da banda;
   * imagem;
   * descrição resumida;
   * opção para visualizar detalhes;
   * opção para remover dos favoritos.

### Fluxos alternativos

#### Nenhuma banda favoritada

1. A API não encontra bandas favoritas.
2. O sistema informa que a coleção está vazia.
3. O sistema apresenta uma opção para acessar o catálogo de bandas.

### Pós-condições

* Nenhum dado é alterado.
* Somente as bandas favoritas do usuário atual são apresentadas.

---

## 20. UC20 — Criar lista de reprodução

### Objetivo

Permitir que o usuário crie uma lista para organizar músicas.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.

### Entradas

* nome da lista;
* descrição opcional;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário acessa a seção de listas de reprodução.
2. O usuário seleciona a opção de criar uma nova lista.
3. O sistema apresenta o formulário.
4. O usuário informa o nome e, opcionalmente, uma descrição.
5. O frontend envia os dados para a Web API.
6. A API valida as informações.
7. O sistema cria a lista vinculada ao usuário.
8. O sistema apresenta uma mensagem de confirmação.
9. O usuário é direcionado para os detalhes da nova lista.

### Fluxos alternativos

#### Nome não informado

1. O usuário tenta criar a lista sem informar um nome.
2. O sistema não realiza o cadastro.
3. O sistema informa que o nome é obrigatório.

#### Nome inválido

1. O nome não atende aos limites definidos pelo sistema.
2. A lista não é criada.
3. O sistema apresenta uma mensagem de validação.

#### Usuário não autenticado

1. Um visitante tenta criar uma lista.
2. O sistema não realiza a operação.
3. O visitante é direcionado para o login.

### Pós-condições

* Uma nova lista de reprodução é criada.
* A lista pertence exclusivamente ao usuário que a criou.
* Inicialmente, a lista não possui músicas.

---

## 21. UC21 — Visualizar listas de reprodução

### Objetivo

Permitir que o usuário consulte as listas de reprodução que criou.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.

### Entradas

* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário acessa a página “Minhas listas”.
2. O frontend solicita à Web API as listas do usuário.
3. A API consulta somente as listas relacionadas ao usuário atual.
4. A API retorna os resultados.
5. O sistema apresenta:

   * nome da lista;
   * descrição;
   * quantidade de músicas;
   * data de criação;
   * opção para visualizar detalhes;
   * opção para excluir a lista.

### Fluxos alternativos

#### Nenhuma lista criada

1. A API não encontra listas para o usuário.
2. O sistema informa que o usuário ainda não criou listas.
3. O sistema apresenta uma opção para criar a primeira lista.

### Pós-condições

* Nenhum dado é alterado.
* O usuário visualiza somente suas próprias listas.

---

## 22. UC22 — Visualizar detalhes de uma lista

### Objetivo

Apresentar as informações e as músicas de uma lista de reprodução específica.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* A lista deve existir.
* A lista deve pertencer ao usuário atual.

### Entradas

* identificador da lista;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário seleciona uma de suas listas.
2. O frontend solicita os detalhes à Web API.
3. A API localiza a lista.
4. A API confirma que a lista pertence ao usuário.
5. A API consulta as músicas relacionadas.
6. O sistema apresenta:

   * nome;
   * descrição;
   * data de criação;
   * músicas adicionadas;
   * botão visual de reprodução;
   * opção para remover músicas;
   * opção para adicionar novas músicas.

### Fluxos alternativos

#### Lista não encontrada

1. A API não localiza a lista.
2. O sistema informa que a lista não foi encontrada.

#### Lista pertence a outro usuário

1. A API identifica que a lista não pertence ao usuário atual.
2. O acesso aos detalhes é negado.
3. O sistema apresenta uma mensagem de acesso não permitido.

#### Lista vazia

1. A lista existe, mas não possui músicas.
2. O sistema informa que a lista está vazia.
3. O sistema apresenta uma opção para adicionar músicas.

### Pós-condições

* Nenhum dado é alterado.

---

## 23. UC23 — Adicionar música à lista

### Objetivo

Permitir que o usuário inclua uma música em uma de suas listas de reprodução.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* A lista deve existir.
* A lista deve pertencer ao usuário atual.
* A música deve existir no catálogo.
* A música ainda não deve estar presente na lista.

### Entradas

* identificador da lista;
* identificador da música;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário seleciona uma música.
2. O usuário escolhe a opção de adicionar à lista.
3. O sistema apresenta as listas pertencentes ao usuário.
4. O usuário seleciona uma lista.
5. O frontend envia os identificadores para a Web API.
6. A API verifica se a lista pertence ao usuário.
7. A API verifica se a música existe.
8. A API verifica se a música já está na lista.
9. O sistema adiciona a música.
10. O sistema apresenta uma mensagem de confirmação.

### Fluxos alternativos

#### Música já adicionada

1. A API identifica que a música já pertence à lista.
2. Um novo registro não é criado.
3. O sistema informa que a música já está na lista.

#### Lista não pertence ao usuário

1. A lista informada pertence a outro usuário.
2. A música não é adicionada.
3. O sistema apresenta uma mensagem de acesso não permitido.

#### Música não encontrada

1. A API não encontra a música.
2. A operação não é realizada.
3. O sistema informa que a música não foi encontrada.

#### Usuário sem listas

1. O usuário tenta adicionar uma música, mas ainda não possui listas.
2. O sistema informa que é necessário criar uma lista.
3. O sistema apresenta uma opção para criar uma nova lista.

### Pós-condições

* A música passa a fazer parte da lista selecionada.
* A quantidade de músicas da lista é atualizada.

---

## 24. UC24 — Remover música da lista

### Objetivo

Permitir que o usuário remova uma música de uma lista de reprodução.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* A lista deve existir.
* A lista deve pertencer ao usuário.
* A música deve estar presente na lista.

### Entradas

* identificador da lista;
* identificador da música;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário acessa os detalhes de uma lista.
2. O usuário localiza a música que deseja remover.
3. O usuário seleciona a opção de remover.
4. O frontend envia a solicitação para a Web API.
5. A API confirma que a lista pertence ao usuário.
6. A API localiza a música dentro da lista.
7. O sistema remove a associação.
8. O sistema apresenta uma mensagem de confirmação.
9. A listagem de músicas é atualizada.

### Fluxos alternativos

#### Música não pertence à lista

1. A API não encontra a música dentro da lista.
2. Nenhuma alteração é realizada.
3. O sistema informa que a música não pertence à lista.

#### Lista pertence a outro usuário

1. A API identifica que a lista pertence a outro usuário.
2. A operação é negada.
3. O sistema apresenta uma mensagem de acesso não permitido.

### Pós-condições

* A música deixa de fazer parte da lista.
* A música permanece disponível no catálogo.
* Outros favoritos e listas não são afetados.

---

## 25. UC25 — Excluir lista de reprodução

### Objetivo

Permitir que o usuário exclua uma lista de reprodução criada por ele.

### Ator principal

Usuário autenticado.

### Pré-condições

* O usuário deve estar autenticado.
* A lista deve existir.
* A lista deve pertencer ao usuário atual.

### Entradas

* identificador da lista;
* identificador do usuário obtido por meio da sessão.

### Fluxo principal

1. O usuário acessa suas listas.
2. O usuário seleciona a opção de excluir uma lista.
3. O sistema solicita a confirmação da exclusão.
4. O usuário confirma.
5. O frontend envia a solicitação para a Web API.
6. A API verifica se a lista pertence ao usuário.
7. O sistema remove os itens associados à lista.
8. O sistema exclui a lista.
9. O sistema apresenta uma mensagem de confirmação.
10. O usuário retorna para a página de suas listas.

### Fluxos alternativos

#### Usuário cancela a exclusão

1. O usuário não confirma a exclusão.
2. Nenhuma alteração é realizada.
3. O usuário permanece na página atual.

#### Lista não encontrada

1. A API não localiza a lista.
2. Nenhuma alteração é realizada.
3. O sistema informa que a lista não foi encontrada.

#### Lista pertence a outro usuário

1. A API identifica que a lista pertence a outro usuário.
2. A exclusão é negada.
3. O sistema apresenta uma mensagem de acesso não permitido.

### Pós-condições

* A lista e seus itens associados deixam de existir.
* As músicas continuam cadastradas no catálogo.
* Os favoritos do usuário não são alterados.

## 26. Regras de negócio consolidadas

### 26.1 Usuários e autenticação

1. Todo usuário deverá possuir nome, endereço de e-mail e senha.
2. O endereço de e-mail será obrigatório e não poderá ser utilizado por mais de um usuário.
3. A comparação de e-mails não deverá diferenciar letras maiúsculas de minúsculas.
4. O usuário deverá estar autenticado para acessar assinatura, favoritos e listas de reprodução.
5. O usuário autenticado será identificado por meio dos dados armazenados na sessão.
6. O sistema não deverá apresentar a senha do usuário nas respostas da Web API.
7. O logout deverá encerrar a sessão atual.
8. O login será simplificado e não utilizará ASP.NET Core Identity nem JWT.

### 26.2 Catálogo musical

1. Uma banda poderá possuir vários álbuns.
2. Um álbum deverá pertencer a apenas uma banda.
3. Um álbum poderá possuir várias músicas.
4. Uma música deverá pertencer a apenas um álbum.
5. O título da música será obrigatório.
6. O nome da banda será obrigatório.
7. O título do álbum será obrigatório.
8. O botão de reprodução será apenas visual.
9. O arquivo de áudio não será armazenado no banco de dados.
10. O banco armazenará somente o caminho ou o nome do arquivo relacionado à música.
11. Os arquivos de áudio e imagens utilizados na execução local deverão estar incluídos no repositório do projeto.

### 26.3 Pesquisa

1. A pesquisa deverá localizar bandas pelo nome.
2. A pesquisa deverá localizar músicas pelo título.
3. A pesquisa não deverá diferenciar letras maiúsculas de minúsculas.
4. O termo de pesquisa será obrigatório.
5. A consulta deverá ocorrer diretamente no banco de dados.
6. A aplicação não deverá carregar todo o catálogo para realizar o filtro em memória.
7. As consultas somente para leitura deverão utilizar `AsNoTracking()` quando apropriado.
8. A consulta deverá ser assíncrona.
9. Os campos utilizados frequentemente na busca deverão possuir índices quando apropriado.
10. A quantidade de resultados devolvidos deverá ser limitada para evitar consultas desnecessariamente grandes.

### 26.4 Planos

1. Todo plano deverá possuir nome, descrição, valor e situação.
2. O valor do plano deverá ser maior que zero.
3. Somente planos ativos poderão ser contratados.
4. O nome do plano será obrigatório.
5. O sistema deverá apresentar ao usuário o nome e o valor do plano antes da confirmação da contratação.

### 26.5 Assinaturas

1. Uma assinatura deverá estar relacionada a um usuário e a um plano.
2. A assinatura somente poderá ser ativada após a aprovação do pagamento.
3. Um pagamento negado não poderá ativar a assinatura.
4. Um usuário poderá possuir somente uma assinatura ativa por vez.
5. Quando uma nova assinatura for aprovada, ela passará a representar o plano atual do usuário.
6. A assinatura deverá possuir uma situação identificável, como ativa, inativa ou encerrada.
7. A assinatura deverá registrar a data de início quando for ativada.
8. Um usuário sem assinatura ativa poderá consultar os planos disponíveis.

### 26.6 Autorização de pagamento

1. O gateway de pagamento será simulado internamente pela aplicação.
2. A solicitação de autorização deverá enviar:

   * nome do usuário;
   * nome do plano;
   * valor do plano.
3. O gateway deverá devolver um resultado de aprovação ou negação.
4. O resultado deverá possuir uma mensagem explicativa.
5. Uma aprovação poderá possuir um código de autorização simulado.
6. Toda tentativa de pagamento deverá ser registrada como transação aprovada ou negada.
7. Uma transação negada deverá permanecer registrada.
8. A regra de aprovação ou negação deverá ser previsível para facilitar a demonstração do projeto.
9. O gateway não deverá ser acionado quando o usuário ou o plano não forem encontrados.
10. O gateway não deverá ser acionado quando o valor do plano for inválido.
11. Não serão implementadas notificações relacionadas às transações.

### 26.7 Músicas favoritas

1. Somente usuários autenticados poderão favoritar músicas.
2. Uma música deverá existir antes de ser favoritada.
3. Uma mesma música não poderá ser favoritada duas vezes pelo mesmo usuário.
4. Usuários diferentes poderão favoritar a mesma música.
5. A remoção de um favorito não deverá excluir a música do catálogo.
6. A página de músicas favoritas deverá apresentar somente os registros do usuário atual.
7. O relacionamento entre usuário e música favorita deverá possuir uma restrição que impeça duplicidades.

### 26.8 Bandas favoritas

1. Somente usuários autenticados poderão favoritar bandas.
2. Uma banda deverá existir antes de ser favoritada.
3. Uma mesma banda não poderá ser favoritada duas vezes pelo mesmo usuário.
4. Usuários diferentes poderão favoritar a mesma banda.
5. A remoção de um favorito não deverá excluir a banda do catálogo.
6. A página de bandas favoritas deverá apresentar somente os registros do usuário atual.
7. O relacionamento entre usuário e banda favorita deverá possuir uma restrição que impeça duplicidades.

### 26.9 Listas de reprodução

1. Somente usuários autenticados poderão criar e gerenciar listas de reprodução.
2. Toda lista deverá possuir um nome.
3. A descrição da lista será opcional.
4. Toda lista deverá pertencer a apenas um usuário.
5. Um usuário poderá possuir várias listas.
6. O usuário somente poderá visualizar, alterar ou excluir suas próprias listas.
7. Uma lista poderá possuir várias músicas.
8. Uma música poderá pertencer a várias listas.
9. Uma mesma música não poderá aparecer duas vezes na mesma lista.
10. A associação entre lista e música deverá possuir uma restrição que impeça duplicidades.
11. A exclusão de uma lista deverá remover seus itens associados.
12. A exclusão de uma lista não deverá excluir as músicas do catálogo.
13. A remoção de uma música da lista não deverá alterar seus favoritos.
14. Uma lista poderá existir sem possuir músicas.

### 26.10 Integridade dos dados

1. Os relacionamentos entre entidades deverão utilizar chaves estrangeiras.
2. O banco deverá impedir registros duplicados de favoritos.
3. O banco deverá impedir que uma música seja adicionada duas vezes à mesma lista.
4. A exclusão de registros associativos não deverá excluir usuários, bandas ou músicas.
5. As entidades principais deverão possuir identificadores próprios.
6. Datas de criação deverão ser registradas quando forem necessárias para o funcionamento ou a apresentação da funcionalidade.
7. As validações de domínio não deverão ficar exclusivamente nos controladores.
8. Os controladores deverão encaminhar as solicitações para a camada de aplicação.
9. O acesso ao banco deverá ocorrer por meio dos repositórios e do Entity Framework Core.

---

## 27. Decisões técnicas relacionadas aos casos de uso

1. A solução utilizará ASP.NET Core Web API no backend.
2. O frontend será desenvolvido com ASP.NET Core MVC.
3. O frontend MVC consumirá a Web API por meio de requisições HTTP.
4. O banco local será o SQL Server Express LocalDB.
5. O acesso a dados será implementado com Entity Framework Core.
6. A criação e evolução do banco serão controladas por migrações.
7. O padrão Repository será utilizado para as operações de acesso a dados.
8. As dependências serão configuradas com o mecanismo de injeção de dependência do ASP.NET Core.
9. Os dados iniciais do catálogo serão inseridos automaticamente pela aplicação.
10. Os arquivos de áudio serão mantidos fora do banco de dados.
11. A documentação detalhada permanecerá na pasta `documentacao`.
12. O `README.md` será direcionado principalmente à execução do sistema, ao roteiro de testes e às respostas categóricas da rubrica.
