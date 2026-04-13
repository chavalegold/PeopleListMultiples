$(() => {

    let count = 0;

    $("#addRow").on('click', function () {

        count++;


        $("#people-rows").append(` <div class="row d-flex flex-wrap flex-row gap-1 justify-content-center card card-body bg-light mt-3" mb-4>
                <div class="col-md-4">
                    <input type="text" class="form-control" placeholder="First Name" name="people[${count}].FirstName" />
                </div>
                <div class="col-md-4">
                    <input type="text" class="form-control" placeholder="Last Name" name="people[${count}].LastName" />
                </div>
                <div class="col-md-3">
                    <input type="text" class="form-control" placeholder="Age" name="people[${count}].Age" />
                </div>
            </div>`)
    })

   
})