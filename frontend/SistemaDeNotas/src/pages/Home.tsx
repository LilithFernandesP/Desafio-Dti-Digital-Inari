import '../App.css'
import Navbar from "../Components/Navbar.tsx";
import AdicionarAlunos from "../Components/AdicionarAlunos.tsx";
import ListarAlunos from "../Components/ListarAlunos.tsx";
import MediaPorMateria from "../Components/MediaPorMateria.tsx";
import 'react-toastify/dist/ReactToastify.css';

// O app começa aqui
function Home() {
    return (
        <div className="App flex flex-col w-full gap-2">
            <Navbar/>
            <div className="flex flex-col w-full">
                <div className="flex flex-col md:flex-row w-full p-2">
                    <AdicionarAlunos/>
                    <MediaPorMateria/>
                </div>
                <ListarAlunos/>

            </div>

        </div>
    )
}

export default Home
