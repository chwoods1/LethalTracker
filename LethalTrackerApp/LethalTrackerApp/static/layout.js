const hamburger = document.getElementById('hamburger');
    const sidenav   = document.getElementById('sidenav');
    const overlay   = document.getElementById('overlay');

    hamburger.addEventListener('click', () => {
      sidenav.classList.toggle('open');
      overlay.classList.toggle('active');
    });

    overlay.addEventListener('click', () => {
      sidenav.classList.remove('open');
      overlay.classList.remove('active');
    });

const mq = window.matchMedia('(max-width: 768px)');
const form = document.querySelector('.searchBarForm');
const sidenavEntries = document.querySelector('.nav-entries');

function handleLayout(e) {
    if (e.matches) {
        sidenavEntries.prepend(form);
    } else {
        document.querySelector('.TopRightNavSearchBar').appendChild(form);
    }
}

mq.addEventListener('change', handleLayout);
handleLayout(mq); 

function shrinkTextToFit() {
  const deathTexts = document.querySelectorAll('.death-info p');
  
  deathTexts.forEach(p => {
    const container = p.parentElement;
    let fontSize = 16; // starting font size
    
    p.style.fontSize = fontSize + 'px';
    
    // Keep shrinking until it fits
    while (p.scrollWidth > container.offsetWidth && fontSize > 8) {
      fontSize -= 0.5;
      p.style.fontSize = fontSize + 'px';
    }
  });
}

window.addEventListener('load', shrinkTextToFit);

window.addEventListener('resize', shrinkTextToFit);