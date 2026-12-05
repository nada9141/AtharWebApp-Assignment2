// External script: shared by every page through _Layout.cshtml

// ----- Global variables -----
var slideIndex = 1;

// ----- Greeting (runs when the home page loads) -----
function start() {
  var hour = new Date().getHours();
  var greeting = "";
  if (hour < 12) {
    greeting = "Good morning";
  } else if (hour < 18) {
    greeting = "Good afternoon";
  } else {
    greeting = "Good evening";
  }
  document.getElementById("welcome").innerHTML = greeting + "! Pick an opportunity today and be the reason someone smiles.";
  showCity("All");
}

// ----- Show only the rows of the chosen city -----
// The rows now come from the database, so we loop over however many there are.
function showCity(city) {
  var rows = document.getElementsByClassName("opp-row");
  var i = 0;
  var shown = 0;
  while (i < rows.length) {
    var rowCity = rows[i].getElementsByClassName("opp-city")[0].innerHTML;
    if (city == "All" || rowCity == city) {
      rows[i].style.display = "table-row";
      shown++;
    } else {
      rows[i].style.display = "none";
    }
    i++;
  }
  var counter = document.getElementById("oppCount");
  if (counter != null) {
    counter.innerHTML = "Opportunities shown: " + shown;
  }
}

// ----- Photo gallery -----
function showSlide(n) {
  var picture = "";
  var text = "";
  switch (n) {
    case 1:
      picture = "https://plus.unsplash.com/premium_photo-1681493792027-22c4c22d2067?auto=format&fit=crop&w=720&q=80";
      text = "A meal handed out with a smile makes a difference in a whole family's day.";
      break;
    case 2:
      picture = "https://plus.unsplash.com/premium_photo-1661769800950-a36da6a69d44?auto=format&fit=crop&w=720&q=80";
      text = "One hour of your time teaches a child a new letter.";
      break;
    default:
      picture = "https://plus.unsplash.com/premium_photo-1663076301966-13da19785af4?auto=format&fit=crop&w=720&q=80";
      text = "A tree planted today shades the neighborhood for many years.";
  }
  document.getElementById("slideBox").innerHTML = "<img src='" + picture + "' width='360' height='220' alt='Volunteering photo'><p>" + text + "</p>";
}

function nextSlide() {
  slideIndex++;
  if (slideIndex > 3) { slideIndex = 1; }
  showSlide(slideIndex);
}

function previousSlide() {
  slideIndex--;
  if (slideIndex < 1) { slideIndex = 3; }
  showSlide(slideIndex);
}

// ----- Ideas list (dynamic elements) -----
function addIdea() {
  var text = document.getElementById("ideaInput").value;
  if (text == "") {
    window.alert("Please write your idea first.");
  } else {
    var item = document.createElement("li");
    item.textContent = text;
    document.getElementById("ideaList").appendChild(item);
    document.getElementById("ideaInput").value = "";
  }
}

function clearIdeas() {
  document.getElementById("ideaList").innerHTML = "";
}

// ----- Mouse and focus events -----
function focusField(x) { x.style.backgroundColor = "yellow"; }
function blurField(x) { x.style.backgroundColor = "white"; }
function highlight(x) { x.style.backgroundColor = "#fff3d6"; x.style.color = "#12263a"; }
function unhighlight(x) { x.style.backgroundColor = ""; x.style.color = ""; }

// ----- Form validation (in the browser, before the form is sent to the server) -----
// Returning true sends the form to the controller, which validates it again on the server.
function validateLogin() {
  var email = document.forms["loginForm"]["Email"].value;
  var password = document.forms["loginForm"]["Password"].value;
  if (email == "") {
    window.alert("Email must be filled out");
    return false;
  }
  if (password == "") {
    window.alert("Password must be filled out");
    return false;
  }
  return true;
}

function validateSignup() {
  var name = document.forms["signupForm"]["FullName"].value;
  var city = document.forms["signupForm"]["City"].value;
  var password = document.forms["signupForm"]["Password"].value;
  var confirm = document.forms["signupForm"]["ConfirmPassword"].value;
  if (name == "") {
    window.alert("Name must be filled out");
    return false;
  }
  if (city == "") {
    window.alert("Please choose your city");
    return false;
  }
  if (password.length < 8) {
    window.alert("Password must be at least 8 characters");
    return false;
  }
  if (password != confirm) {
    window.alert("The passwords do not match");
    return false;
  }
  return true;
}

function resetMessage() {
  var result = document.getElementById("result");
  if (result != null) {
    result.innerHTML = "";
  }
}
