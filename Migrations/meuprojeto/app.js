document.getElementById('userForm').addEventListener('submit', async function(event) {
  event.preventDefault();

  const nome = document.getElementById('nome').value.trim();
  const email = document.getElementById('email').value.trim();
  const senha = document.getElementById('senha').value.trim();

  try {
    const resposta = await fetch('http://localhost:5024/api/facebook', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ Nome: nome, Email: email, Senha: senha })
    });

    if (!resposta.ok) {
      throw new Error('Erro ao salvar usuário');
    }

    document.getElementById('mensagem').textContent = 'Usuário cadastrado com sucesso! Redirecionando...';
    this.reset();

    setTimeout(() => {
      window.location.href = 'feed.html';
    }, 1500);

  } catch (error) {
    document.getElementById('mensagem').textContent = error.message;
  }
});
