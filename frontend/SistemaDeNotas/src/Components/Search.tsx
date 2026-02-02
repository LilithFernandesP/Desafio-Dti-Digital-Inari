import React from 'react'

const Search = ({searchTerm, setSearchTerm}) => {
    return(
        <div className='search'>
            <div>
            <img  src="Search.svg" alt="Search_icon" />

            <input type="text"
            placeholder='Matricula ou nome'
            value ={searchTerm}
            onChange={(event)=> setSearchTerm(event.target.value)}
            />
            </div>
        </div>
    )
}
export default Search