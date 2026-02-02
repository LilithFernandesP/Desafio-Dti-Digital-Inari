import { useEffect, useState } from 'react';
import Search from "./Search.tsx";
import {useDebounce} from 'react-use';


const API_URL = 'http://localhost:5146/api/Alunos';

type AlunoResponse = {
    matricula: number;
    nome: string;
    frequencia: number;
    notas: number[];
    media: number;
};

const ListarAlunos = () => {
    const [alunos, setAlunos] = useState<AlunoResponse[]>([]);
    const [acimaMedia, setAcimaMedia] = useState<AlunoResponse[]>([]);
    const [frequenciaBaixa, setFrequenciaBaixa] = useState<AlunoResponse[]>([]);
    const [loading, setLoading] = useState(true);

    const [searchTerm, setSearchTerm] = useState('');
    const [debouncedSearchTerm, setDebouncedSearchTerm] = useState('');
    useDebounce(() => setDebouncedSearchTerm(searchTerm), 500, [searchTerm])



    useEffect(() => {
        let query = "";
        const trimmed = debouncedSearchTerm.trim();
        if (trimmed !== "") {
            query = Number(trimmed)
                ? `?matricula=${trimmed}`
                : `?pesquisa=${trimmed}`;
        }
        Promise.all([
            fetch(`${API_URL}${query}`).then(res => res.json()),
            fetch(`${API_URL}/acima-media`).then(res => res.json()),
            fetch(`${API_URL}/frequencia-baixa`).then(res => res.json()),
        ])
            .then(([todos, acima, baixa]) => {
                setAlunos(todos);
                setAcimaMedia(acima);
                setFrequenciaBaixa(baixa);
            })
            .finally(() => setLoading(false));
        console.log(query);
    }, [debouncedSearchTerm]);

    if (loading) {
        return <div className="p-4">Carregando alunos...</div>;
    }

    return (
        <div className="w-full flex flex-col p-2 gap-4">
            <div className="w-full md:w-1/2 px-2 mb-4">
                <Search searchTerm={searchTerm} setSearchTerm={setSearchTerm} />
            </div>
            <div className="w-full flex flex-col md:flex-row p-2 gap-4">
            {/* COLUNA ESQUERDA */}
            <div className="w-full mx-auto overflow-x-auto p-4 border border-[#c3b9b3]">
                <h2 className="text-xl font-bold mb-4">Todos os alunos</h2>

                <table className="w-full border border-[#c3b9b3]">
                    <thead>
                    <tr>
                        <th className="border p-2">Matrícula</th>
                        <th className="border p-2">Nome</th>
                        <th className="border p-2">M1</th>
                        <th className="border p-2">M2</th>
                        <th className="border p-2">M3</th>
                        <th className="border p-2">M4</th>
                        <th className="border p-2">M5</th>
                        <th className="border p-2">Média</th>
                        <th className="border p-2">Frequência</th>
                    </tr>
                    </thead>
                    <tbody>
                    {alunos.map(aluno => (
                        <tr key={aluno.matricula}>
                            <td className="border p-2 text-center">{aluno.matricula}</td>
                            <td className="border p-2">{aluno.nome}</td>

                            {aluno.notas.map((nota, index) => (
                                <td key={index} className="border p-2">
                                    {nota}
                                </td>
                            ))}

                            <td className={`border p-2 text-center ${
                                aluno.media >= 6 ? 'text-[#c1de48]' : ''
                            }`}>
                                {aluno.media.toFixed(1)}
                            </td>
                            <td
                                className={`border p-2 text-center ${
                                    aluno.frequencia < 75 ? 'text-red-500' : ''
                                }`}
                            >
                                {aluno.frequencia}%
                            </td>

                        </tr>
                    ))}
                    </tbody>
                </table>
            </div>

            {/* COLUNA DIREITA */}
            <div className="flex flex-col gap-3 md:w-1/2 items-center justify-center text-center border border-[#c3b9b3]">
                {/* ACIMA DA MÉDIA */}
                <div className="w-full mx-auto p-4">
                    <h2 className="text-lg font-bold mb-2">Acima da média da turma</h2>
                    <ul className="pl-5">
                        {acimaMedia.map(aluno => (
                            <li key={aluno.matricula}>
                                {aluno.nome} — média {aluno.media.toFixed(1)}
                            </li>
                        ))}
                    </ul>
                </div>
                <hr className="h-2 w-full" />
                {/* FREQUÊNCIA BAIXA */}
                <div className="w-full mx-auto p-4">
                    <h2 className="text-lg font-bold mb-2">Frequência abaixo de 75%</h2>

                    <ul className="pl-5">
                        {frequenciaBaixa.map(aluno => (
                            <li key={aluno.matricula}>
                                {aluno.nome} — {aluno.frequencia}%
                            </li>
                        ))}
                    </ul>
                </div>
            </div>
        </div>
        </div>
    );
};

export default ListarAlunos;
