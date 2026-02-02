import  { useEffect, useState } from 'react';

type MediaMateria = {
    disciplina: string;
    media: number;
};

const MediaPorMateria = () => {
    const [medias, setMedias] = useState<MediaMateria[]>([]);
    const [loading, setLoading] = useState(true);
    const [erro, setErro] = useState('');

    useEffect(() => {
        const fetchMedias = async () => {
            try {
                const response = await fetch(
                    'http://localhost:5146/api/Alunos/media-turma'
                );

                if (!response.ok) {
                    throw new Error('Erro ao buscar médias');
                }

                const data = await response.json();
                const mediasConvertidas = Object.entries(data).map(
                    ([disciplina, media]) => ({
                        disciplina,
                        media: Number(media)
                    })
                );

                setMedias(mediasConvertidas);
            } catch (err) {
                setErro('Não foi possível carregar as médias da turma');
            } finally {
                setLoading(false);
            }
        };

        fetchMedias();
    }, []);

    if (loading) {
        return <p className="text-center">Carregando médias…</p>;
    }

    if (erro) {
        return <p className="text-center text-red-500">{erro}</p>;
    }

    return (
        <div className="w-full max-w-xl mx-auto p-4">
            <h2 className="text-xl font-bold mb-4">
                Média da turma por matéria
            </h2>

            <table className="w-full border-collapse">
                <thead>
                <tr>
                    <th className="border p-2 text-left">Matéria</th>
                    <th className="border p-2 text-center">Média</th>
                </tr>
                </thead>
                <tbody>
                {medias.map((item) => (
                    <tr key={item.disciplina}>
                        <td className="border p-2">
                            {item.disciplina}
                        </td>
                        <td
                            className={`border p-2 text-center font-semibold ${
                                item.media < 6
                                    ? 'text-red-500'
                                    : 'text-green-600'
                            }`}
                        >
                            {item.media.toFixed(1)}
                        </td>
                    </tr>
                ))}
                </tbody>
            </table>
        </div>
    );
};

export default MediaPorMateria;
