import { useState } from 'react';
import {toast, ToastContainer} from 'react-toastify';
import 'react-toastify/dist/ReactToastify.css';

const AdicionarAlunos = () => {
    const [texto, setTexto] = useState('');

    const handleSubmit = async () => {
        if (!texto.trim()) {
            toast.error('O campo de texto está vazio');
            return;
        }

        const linhas = texto.split('\n');

        const alunos = [];

        for (let i = 0; i < linhas.length; i++) {
            const linha = linhas[i].trim();
            if (!linha) continue;

            const partes = linha.split(' ');

            if (partes.length < 7) {
                toast.error(`Linha ${i + 1} está incompleta`);
                return;
            }

            const nome = partes[0];
            if (!nome) {
                toast.error(`Linha ${i + 1}: nome inválido`);
                return;
            }

            const notas = partes
                .slice(partes.length - 6, partes.length - 1)
                .map(Number);

            if (notas.some(n => isNaN(n) || n < 0 || n > 10)) {
                toast.error(`Linha ${i + 1}: notas inválidas`);
                return;
            }

            const frequencia = parseInt(partes[6].replace('%', ''));

            if (isNaN(frequencia) || frequencia < 0 || frequencia > 100) {
                toast.error(`Linha ${i + 1}: frequência inválida`);
                return;
            }

            alunos.push({
                nome,
                frequencia,
                notas: notas.map(valor => ({ valor }))
            });
        }

        if (alunos.length === 0) {
            toast.error('Nenhum aluno válido para enviar');
            return;
        }

        try {
            const response = await fetch(
                'http://localhost:5146/api/Alunos/lista',
                {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(alunos)
                }
            );

            if (!response.ok) {
                throw new Error('Erro ao salvar alunos');
            }

            toast.success('Alunos cadastrados com sucesso!');
            setTexto('');

            setTimeout(() => {
                window.location.reload();
            }, 1500);
        } catch (error) {
            toast.error('Erro ao enviar os dados para o servidor');
        }
    };

    return (
        <div className="w-full flex flex-col gap-2 mx-auto p-4">
            <h1 className="text-xl font-bold">Adicionar alunos</h1>

            <textarea
                className="w-full border rounded p-2 h-40"
                placeholder="João 7 8 6 9 10 80%"
                value={texto}
                onChange={(e) => setTexto(e.target.value)}
            />

            <button
                onClick={handleSubmit}
                className="bg-[#23498e] px-4 py-2 rounded self-end text-white"
            >
                Enviar
            </button>
            <ToastContainer />
        </div>
    );
};

export default AdicionarAlunos;
