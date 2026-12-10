# Diário de Decisões - MensageiroIF

Data de Início: 2026-01-16
Equipe: (Preencher com nomes)

---

## Decisão 1: Arquitetura de Comunicação
**Data**: 2026-01-16
**Decisão**: Manter arquitetura centrada em arquivo, sem implementar caixas de entrada por usuário
**Alternativas Descartadas**:
- Implementar caixas_servidor.txt, caixa_<nome>.txt (mais complexa, requer modelo de roteamento)
**Justificativa**: 
- Prototipagem rápida com histórico compartilhado funciona para demonstração
- Simplicidade: um arquivo de eventos para auditoria + um histórico de mensagens
- Será documentado como limitação
**Impacto**: 
- Todos os clientes veem o mesmo histórico
- Servidor só auditoria; não faz roteamento ativo
**Responsável**: [Nome]

---

## Decisão 2: Protocolo de Comunicação
**Data**: 2026-01-16
**Decisão**: Estender protocolo com eventos do próprio sistema (ENTROU, SAIU, CADASTRO, ENVIOU)
**Alternativas Descartadas**:
- Implementar comandos completos (LOGIN, LISTAR, HISTORICO, SAIR, OK, LISTA, ERRO)
**Justificativa**:
- Requisito de aula pode ser alterado; para esta versão, prototipagem rápida suficiente
- Eventos de sistema já registram ações importantes
- Formato simples: COMANDO|param1|param2|data|corpo
**Impacto**: 
- Clientes não implementam LOGIN/SAIR explícitos (apenas evento de ENTROU/SAIU)
- Sem lista de online dinâmica no servidor
**Decisão Futura**: Implementar protocolo completo com caixa de tarefas antes de produção
**Responsável**: [Nome]

---

## Decisão 3: Caminhos de Arquivo
**Data**: 2026-01-16
**Decisão**: Centralizar em C:\MensageiroIF\ com classe CaminhosPadrao
**Alternativas Descartadas**:
- %LocalAppData% (cliente/servidor com pastas diferentes)
- Caminho relativo (dependência de pasta de execução)
- Permitir configuração em arquivo config (complexidade desnecessária para MVP)
**Justificativa**:
- Caminho fixo garante que servidor e clientes compartilham mesmos arquivos
- Todos os arquivos (eventos.txt, historico.txt, usuarios.txt) no mesmo lugar
- Facilita debug e testes
**Impacto**:
- Requer carpeta C:\MensageiroIF com permissões de escrita
- Não é portável para Linux/Mac (pode ser alterado depois)
**Responsável**: [Nome]

---

## Decisão 4: Acesso Simultâneo a Arquivo
**Data**: 2026-01-16
**Decisão**: FileStream com FileShare.ReadWrite para leitura/escrita simultânea
**Alternativas Descartadas**:
- Mutex/Lock (complexidade extra)
- SQLite (dependency overkill para MVP)
- Fila message broker (infraestrutura não disponível)
**Justificativa**:
- FileShare.ReadWrite built-in no .NET Framework
- Aceita IOException no catch e retenta no próximo ciclo
- Simples e suficiente para 2-3 usuários simultâneos
**Impacto**:
- Possibilidade de race condition com muitos usuários (< 5 é OK)
- Servidor não cai se arquivo estava em uso
**Responsável**: [Nome]

---

## Decisão 5: Tratamento de Exceções
**Data**: 2026-01-16
**Decisão**: Criar exceções customizadas (CadastroInvalidoException, LoginInvalidoException)
**Alternativas Descartadas**:
- Usar Exception genérica (difícil de diferenciar)
- Usar ArgumentException (não é específica do domínio)
**Justificativa**:
- Separação clara entre erro de negócio (CadastroInvalidoException) e erro de sistema (IOException)
- UI pode tratar cada uma diferente (mostrar mensagem, logging, etc)
**Impacto**:
- Mais classes, mas mais legível e mantível
**Responsável**: [Nome]

---

## Decisão 6: Segurança - Hashing de Senhas
**Data**: 2026-01-16
**Decisão**: Não implementar nesta versão; documentar como limitação
**Alternativas Consideradas**:
- SHA-256 com sal (implementado mas não ativado)
- BCrypt (dependency extra)
- Plaintext com warning (atual)
**Justificativa**:
- MVP não requer segurança em produção
- Usuários são educacionais, não reais
- Facilita debug
**Impacto**:
- Senhas legíveis no arquivo usuarios.txt
- NÃO é adequado para dados reais
**Decisão Futura**: Implementar SHA-256+sal antes de usar com dados reais
**Responsável**: [Nome]

---

## Decisão 7: Interface de Usuário
**Data**: 2026-01-16
**Decisão**: Manter ControleDeLogin com setters desabilitados (simples de usar)
**Alternativas Descartadas**:
- Criar PainelDeConversa com TabControl (complexidade extra para aula presente)
- Disparar eventos customizados (semelhante, ligeiramente mais code)
**Justificativa**:
- Requisito de aula pode ser cumprido com FormEnvio ou com PainelDeConversa; optamos por simples
- Um FormEnvio por sessão funciona para 1-2 usuários
- Pode ser refatorado depois sem quebrar lógica
**Impacto**:
- Interface simples; menos reutilizável
**Decisão Futura**: Se suporte multi-aba for necessário, criar PainelDeConversa
**Responsável**: [Nome]

---

## Decisão 8: Código Legado
**Data**: 2026-01-16
**Decisão**: Remover código não utilizado (Class1, Conversa, MensagemArquivo, etc)
**Alternativas Descartadas**:
- Manter "para referência"
- Mover para pasta Archive
**Justificativa**:
- Reduz confusão; histórico do Git preserva versões antigas
- Projeto mais limpo e fácil de navegar
**Impacto**:
- Perda de código "reference"; garantir que Git está atualizado
**Responsável**: [Nome]

---

## Decisão 9: Uso de IA (GitHub Copilot)
**Data**: 2026-01-16
**Descrição do Uso**:
1. **Geração de Testes**: Copilot sugeriu padrão Assert.ThrowsException para exceções
   - **Aceito e Mantido**: Padrão MSTest correto
2. **Refatoração de Código**: Sugestões de usar FileShare.ReadWrite
   - **Aceito**: Melhor práticas .NET
3. **Exceções Customizadas**: Boilerplate de classes
   - **Aceito**: Padrão descritivo adotado
4. **Documentação CRC**: Inicialmente gerada por prompt
   - **Alterado/Personalizado**: Adaptado para arquitetura real do projeto
5. **Esta Lista de Decisões**: Seguindo template de Diário de Decisões da aula
   - **Aceito**: Baseado em padrões da aula

**Resumo**: Aproximadamente 40% do código foi assistido, 60% foi decisões humanas e ajustes. Nenhum código foi copiado de projetos externos; todas as soluções foram contextualizadas.

**Responsável**: [Nome]

---

## Decisão 10: Teste com RepositorioFalso
**Data**: 2026-01-16
**Decisão**: Manter RepositorioFalso; adicionar teste de regra de negócio
**Alternativas**: Usar RepositorioEmMemoria
**Justificativa**: RepositorioFalso já existe; útil para testes isolados
**Impacto**: Testes podem usar mock de repositório
**Responsável**: [Nome]

---

## Limitações Conhecidas

1. **Sem Caixas de Entrada por Usuário**: Todos veem o histórico
2. **Sem Protocolo Completo**: Apenas ENVIAR/eventos do sistema
3. **Sem Lista de Online**: Manual ou via eventos ENTROU/SAIU
4. **Senhas em Plaintext**: Não é seguro para dados reais
5. **Race Condition com Muitos Usuários**: OK para < 5 simultâneos
6. **Sem Logging Estruturado**: Console.WriteLine ou Debug
7. **Sem Persistência de Conexão**: Clientes/servidor reiniciam perdem estado

---

## Próximas Fases Propostas

1. **Fase 2**: Implementar protocolo completo (LOGIN, LISTAR, OK, ERRO)
2. **Fase 3**: Adicionar caixas por usuário (servidor roteia)
3. **Fase 4**: Hashing SHA-256 de senhas
4. **Fase 5**: Testes automatizados mais amplos
5. **Fase 6**: Logging estruturado (Serilog ou similar)
6. **Fase 7**: Configuração em arquivo XML/JSON

---

**Versão do Documento**: 1.0
**Data da Última Atualização**: 2026-01-16
**Próxima Revisão**: Após implementação das próximas fases
