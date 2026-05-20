const formSubmit = document.querySelector("[type=submit]");

const prixInput = document.querySelector("#prix");
const selectRepas = document.querySelector("#selectRepas");


selectRepas.querySelectorAll("option").
    forEach(o => o.addEventListener("click", 
        e => {
            prixInput.value = e.target.dataset.prix;
            console.log("prix changed");
        }
));

formSubmit