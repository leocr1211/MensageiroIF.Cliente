# MensageiroIF - Messenger Baseado em Arquivo

## Descrição
Sistema educacional de messenger 1-para-1 que utiliza arquivos para comunicação e auditoria, implementado em C# com .NET Framework 4.7.2.

## Equipe
- **Integrantes**: (Preencher com nomes dos membros do grupo)
- **Data de Entrega**: 2026-01-16
- **Disciplina**: (Preencher com nome da disciplina)
- **Professor**: (Preencher com nome)

## Funcionalidades

### Cliente (MensageiroIF.Cliente)
- ✅ Interface gráfica (Windows Forms)
- ✅ Cadastro de usuários
- ✅ Login/Logout
- ✅ Envio de mensagens ponto-a-ponto
- ✅ Visualização de histórico de mensagens
- ✅ Listagem de usuários cadastrados

### Servidor (MensageiroIF.Servidor)
- ✅ Monitoramento de eventos em tempo real
- ✅ Auditoria de ações (login, logout, cadastro, envio)
- ✅ Exibição de eventos no console

## Arquitetura

```
┌─────────────────────────────────────────┐
│         MensageiroIF (Biblioteca)       │
├─────────────────────────────────────────┤
│ Dominio/        → Mensagem, Usuario     │
│ Infraestrutura/ → Repository, Canal     │
│ Funcoes/        → Negócio, Eventos      │
│ Servicos/       → Monitor, Processor    │
│ Excecoes/       → CustomExceptions      │
└─────────────────────────────────────────┘
		 ▲                      ▲
		 │                      │
	┌────┴─────┐          ┌────┴─────┐
	│  Cliente  │          │ Servidor  │
	└───────────┘          └───────────┘
		 │                      │
		 └──────── C:\MensageiroIF (Arquivos) ───────┘
			  eventos.txt │ historico.txt │ usuarios.txt
```

## Estrutura de Arquivos Compartilhados

Localização: `C:\MensageiroIF\`

| Arquivo | Responsável | Formato | Notas |
|---------|-------------|---------|-------|
| `eventos.txt` | FuncoesEventos (escreve) / MonitorEventos (lê) | `EVENTO\|param1\|param2\|data` | Apenas leitura após escrita (append-only) |
| `historico.txt` | RepositorioEmArquivo | `ENVIAR\|remetente\|dest\|data\|corpo` | Histórico compartilhado de mensagens |
| `usuarios.txt` | FuncoesUsuario | `nome\|senha` | Cadastro de usuários (Aviso: senhas plaintext, não usar em produção) |

## Formato do Protocolo

```
ENVIAR|<remetente>|<destinatario>|<data:ISO8601>|<corpo>

Exemplo:
ENVIAR|ana|bruno|2026-01-16T14:32:00|Oi, tudo bem?
```

**Eventos do Sistema** (registrados em eventos.txt):
```
CADASTRO|<usuario>|<data>
ENTROU|<usuario>|<data>
SAIU|<usuario>|<data>
ENVIOU|<remetente>|<destinatario>|<data>|<corpo>
```

## Requisitos

### Mínimos
- Windows 7+ ou equivalente
- .NET Framework 4.7.2 instalado
- Pasta `C:\MensageiroIF\` com permissões de escrita

### Recomendados
- Visual Studio 2019+ ou Visual Studio Code + Omnisharp
- Git para versionamento

## Instalação e Execução

### 1. Compilar o Projeto
```powershell
cd C:\caminho\para\MensageiroIF
msbuild MensageiroIF.slnx /p:Configuration=Release
```

### 2. Executar o Servidor
```powershell
cd MensageiroIF.Servidor\bin\Release
MensageiroIF.Servidor.exe
```
Saída esperada:
```
Servidor iniciado!
Monitorando eventos...
```

### 3. Executar Cliente(s)
```powershell
cd MensageiroIF.Cliente\bin\Release
MensageiroIF.Cliente.exe
```

## Como Usar

### Cadastro Inicial
1. Abrir cliente
2. Preencher "Nome do Usuário" e "Senha"
3. Clicar "Cadastrar"
4. Mensagem "Usuário cadastrado com sucesso" aparece

### Login
1. Preencher credenciais
2. Clicar "Entrar"
3. Formulário de envio de mensagens abre

### Enviar Mensagem
1. Selecionar destinatário no ComboBox
2. Digitar mensagem
3. Clicar "Enviar"
4. Mensagem aparece no histórico

### Ver Histórico
1. Histórico atualiza automaticamente a cada 1 segundo
2. Formato: `ana -> bruno (14:32): Olá`

## Testes

### Executar Testes Unitários
```powershell
cd MensageiroIF.Testes
dotnet test
# ou no Visual Studio: Test → Run All Tests
```

### Testes Implementados
- ✅ AnalisadorDeProtocolo com linha válida
- ✅ AnalisadorDeProtocolo com campo faltando (exceção)
- ✅ AnalisadorDeProtocolo com linha vazia (exceção)
- ✅ AnalisadorDeProtocolo com pipe no texto (preservação)
- ✅ AnalisadorDeProtocolo com destinatário correto
- ✅ AnalisadorDeProtocolo com corpo correto

## Limitações Conhecidas

1. **Sem Caixas de Entrada**: Todos os clientes veem o mesmo histórico
2. **Protocolo Simplificado**: Apenas cmd ENVIAR; sem LOGIN/SAIR/OK/ERRO formais
3. **Sem Roteamento Ativo**: Servidor apenas audita; não entrega mensagens
4. **Senhas Plaintext**: Não adequado para dados sensíveis (ver [DiarioDeDicisoes.md](./DiarioDeDicisoes.md))
5. **Race Conditions**: OK para ~5 usuários simultâneos; usar mutex para mais
6. **Sem Logging Estruturado**: Console.WriteLine / Debug.WriteLine
7. **Sem Multi-idioma**: Português-BR hardcoded

## Decisões de Design

Veja [DiarioDeDicisoes.md](./DiarioDeDicisoes.md) para:
- Justificativa da arquitetura baseada em arquivo
- Rejeição de caixas de entrada por usuário
- Decisão sobre segurança (hash vs plaintext)
- Uso de GitHub Copilot

Veja [CRC.md](./CRC.md) para:
- Fichas de responsabilidade das classes (padrão CRC)
- Tabela de relacionamentos e dependências

## Próximas Fases

**Fase 2** (Proposto):
- Implementar protocolo completo (LOGIN, LISTAR, HISTORICO, OK, ERRO)
- Lista de usuários online dinâmica

**Fase 3** (Proposto):
- Caixas de entrada por usuário
- Servidor como roteador central

**Fase 4** (Proposto):
- Hashing SHA-256+sal para senhas
- Autenticação em duas fases

## Troubleshooting

### Erro: "IOException: arquivo em uso"
- **Causa**: Dois clientes ou servidor + cliente acessando simultâneamente
- **Solução**: Sistema tenta novamente automaticamente; aguarde 1-2 segundos

### Erro: "ProtocoloInvalidoException"
- **Causa**: Mensagem com quebra de linha (\n) ou formato inválido
- **Solução**: Quebras de linha são convertidas em espaço; verificar corpo da mensagem

### Erro: "Usuário não encontrado"
- **Causa**: Usuário não está cadastrado ou digitou nome errado
- **Solução**: Usar "Cadastrar" antes de fazer "Login"

### Servidor não vê eventos
- **Causa**: Cliente escreveu em %LocalAppData%; servidor procura em C:\MensageiroIF
- **Solução**: Pasta `C:\MensageiroIF\` deve existir com permissões de escrita

## Contribuindo

1. Fork este repositório
2. Criar branch para feature (`git checkout -b feature/sua-feature`)
3. Commit mudanças (`git commit -m 'Adiciona sua feature'`)
4. Push para branch (`git push origin feature/sua-feature`)
5. Abrir Pull Request

## Licença

Educacional. Não é licenciado para uso em produção.

## Contato

- **GitHub**: [leocr1211/MensageiroIF.Cliente](https://github.com/leocr1211/MensageiroIF.Cliente)
- **Issues**: Abrir issue neste repositório
- **Email**: (Preencher com e-mail de contato)

---

**Versão**: 1.0  
**Data de Atualização**: 2026-01-16  
**Status**: Em Desenvolvimento
