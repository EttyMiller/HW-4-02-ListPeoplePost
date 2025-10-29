num = 0;

$(() => {
    $("#add-rows").on("click", function () {
        console.log("HIII!!!")
        num++;
        console.log(num);
        AddRow(num);
    })
})

function AddRow(num) {
    console.log("inside!!")
    $("#ppl-rows").append(
        `<div class= row style=margin-bottom:10px;>
            <div class=col-md-4> 
               <input class= form-control type=text name=people[${num}].firstname placeholder=First Name />
            </div>
            <div class=col-md-4>
               <input class=form-control type=text name=people[${num}].lastname placeholder=Last Name />
            </div> <div class=col-md-4>
               <input class=form-control type=text name=people[${num}].age placeholder = Age />
            </div >
        </div >`)
}