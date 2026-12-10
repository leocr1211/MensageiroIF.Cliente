# Fichas CRC - MensageiroIF

## Padrão CRC (Class-Responsibility-Collaboration)

### Classe: Mensagem
**Responsabilidades:**
- Armazenar dados de uma mensagem (remetente, destinatário, corpo, timestamp)
- Validar dados básicos da mensagem
- Implementar igualdade baseada en conteúdo

**Colaboradores:**
- AnalisadorDeProtocolo (cria)
- RepositorioEmArquivo (persiste)
- Dominio (utilizado por)

---

### Classe: Usuario
**Responsabilidades:**
- Armazenar identidade do usuário (nome)
- Validar nome de usuário

**Colaboradores:**
- FuncoesUsuario (cria, valida)
- ControleDeLogin (utiliza)

---

### Classe: AnalisadorDeProtocolo
**Responsabilidades:**
- Analisar linhas de protocolo (formato: COMANDO|param1|param2|...)
- Desserializar em objetos Mensagem
- Validar campos obrigatórios
- Validar datas no formato ISO 8601

**Colaboradores:**
- Mensagem (cria)
- RepositorioEmArquivo (utilizado por)
- Testes (testado por)

---

### Classe: CanalArquivo
**Responsabilidades:**
- Enviar mensagens para arquivo com FileShare.ReadWrite
- Receber todas as mensagens do arquivo
- Garantir que a pasta raiz existe
- Tratar IOException graciosamente

**Colaboradores:**
- RepositorioEmArquivo (utilizado por)
- CaminhosPadrao (utiliza caminhos)

---

### Classe: RepositorioEmArquivo
**Responsabilidades:**
- Guardar mensagens em arquivo
- Listar mensagens do histórico
- Converter entre formato arquivo <-> Mensagem

**Colaboradores:**
- CanalArquivo (utiliza)
- AnalisadorDeProtocolo (utiliza)

---

### Classe: FuncoesUsuario
**Responsabilidades:**
- Cadastrar novos usuários
- Verificar login (validar credenciais)
- Lançar CadastroInvalidoException e LoginInvalidoException apropriadas

**Colaboradores:**
- CaminhosPadrao (acessa caminho usuarios.txt)
- Excecoes (lança)

---

### Classe: FuncoesEventos
**Responsabilidades:**
- Registrar eventos do sistema (ENTROU, SAIU, CADASTRO, ENVIOU)
- Obter lista de eventos para o servidor monitorar
- Limpar caracteres especiais (|, \n, \r)

**Colaboradores:**
- CaminhosPadrao (utiliza CaminhoEventos)
- MonitorEventos (fornece dados)

---

### Classe: MonitorEventos
**Responsabilidades:**
- Monitorar arquivo de eventos continuamente
- Processar eventos novos
- Recuperar de IOException ou arquivo em uso
- Exibir status no console

**Colaboradores:**
- CaminhosPadrao (utiliza)
- ProcessadorEventos (utiliza)
- Excecoes (captura)

---

### Classe: ProcessadorEventos
**Responsabilidades:**
- Processar eventos ENTROU, SAIU, CADASTRO, ENVIOU
- Exibir eventos no console do servidor

**Colaboradores:**
- MonitorEventos (utilizado por)

---

### Classe: CaminhosPadrao
**Responsabilidades:**
- Centralizar caminhos de arquivo do sistema
- Garantir que a pasta raiz (C:\MensageiroIF) existe
- Fornecer constantes para CaminhoEventos, CaminhoHistorico, CaminhoUsuarios

**Colaboradores:**
- Funcoes* (todos utilizam)
- Infraestrutura (utiliza)
- Servicos (utiliza)

---

### Interface: IRepositorioDeMensagens
**Responsabilidades:**
- Contrato para persistência de mensagens
- Definir métodos Guardar(Mensagem) e Listar()

**Colaboradores:**
- RepositorioEmArquivo (implementa)
- RepositorioEmMemoria (implementa)
- RepositorioFalso (implementa para testes)

---

## Tabela de Relacionamentos

| Classe A | Relacionamento | Classe B | Descrição |
|----------|----------------|----------|-----------|
| Mensagem | criada por | AnalisadorDeProtocolo | Desserializa linha de protocolo |
| Mensagem | persistida por | RepositorioEmArquivo | Salva em histórico.txt |
| Usuario | criado por | FuncoesUsuario | Cadastro e validação |
| AnalisadorDeProtocolo | utiliza | Mensagem | Instancia e retorna |
| CanalArquivo | utiliza | CaminhosPadrao | Acessa caminhos |
| RepositorioEmArquivo | utiliza | CanalArquivo | Lê/escreve mensagens |
| RepositorioEmArquivo | utiliza | AnalisadorDeProtocolo | Desserializa histórico |
| FuncoesEventos | utiliza | CaminhosPadrao | Acessa CaminhoEventos |
| FuncoesUsuario | utiliza | CaminhosPadrao | Acessa CaminhoUsuarios |
| MonitorEventos | utiliza | CaminhosPadrao | Acessa CaminhoEventos |
| MonitorEventos | utiliza | ProcessadorEventos | Processa eventos |
| MonitorEventos | captura | ProtocoloInvalidoException | Trata erros |
| RepositorioEmArquivo | implementa | IRepositorioDeMensagens | Contrato |

## Notas de Arquitetura

- **Padrão**: Repository (IRepositorioDeMensagens com RepositorioEmArquivo)
- **Separação de Responsabilidades**: 
  - Dominio: Mensagem, Usuario (apenas dados)
  - Infraestrutura: CanalArquivo, RepositorioEmArquivo (persistência)
  - Funcoes: FuncoesUsuario, FuncoesEventos (operações do negócio)
  - Servicos: MonitorEventos, ProcessadorEventos (orquestração servidor)
- **Acesso a Arquivo**: Centralizado em CaminhosPadrao e CanalArquivo
- **Tratamento de Erros**: IOException capturada graciosamente; exceções customizadas para negócio
