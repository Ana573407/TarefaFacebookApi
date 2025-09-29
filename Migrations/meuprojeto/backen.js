// backend.js
const express = require('express');
const cors = require('cors');
const app = express();

app.use(cors()); // Permite requisições do frontend
app.use(express.json()); // Para ler JSON no corpo da requisição

app.post('/api/facebook', (req, res) => {
  const { Nome, Email, Senha } = req.body;
  console.log('Dados recebidos:', Nome, Email, Senha);

  // Aqui você pode salvar os dados ou só responder que deu certo
  res.status(201).json({ message: 'Usuário cadastrado com sucesso!' });
});

app.listen(5024, () => {
  console.log('Servidor rodando na porta 5024');
});

