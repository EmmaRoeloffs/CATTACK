import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '@/views/HomeView.vue'
import { getStoredToken } from '@/services/session'

const emptyGameView = () => import('@/views/EmptyGameView.vue')

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      component: () => import('@/layouts/PublicLayout.vue'),
      meta: { showWelcomeBanner: true },
      children: [
        { path: '', name: 'home', component: HomeView },
        { path: 'login', name: 'login', component: () => import('@/views/AccountView.vue') },
        { path: 'register', name: 'register', component: () => import('@/views/AccountView.vue') },
      ],
    },
    {
      path: '/',
      component: () => import('@/layouts/GameLayout.vue'),
      beforeEnter: () => getStoredToken() ? true : { name: 'login' },
      children: [
        { path: 'collection', name: 'collection', component: () => import('@/views/CollectionView.vue') },
        { path: 'leaderboard', name: 'leaderboard', component: emptyGameView },
        { path: 'battle', name: 'battle', component: emptyGameView },
        { path: 'shop', name: 'shop', component: emptyGameView },
        { path: 'collection/owned', name: 'owned', component: () => import('@/views/CollectionView.vue') },
        { path: 'collection/upgrade', name: 'upgrade', redirect: { name: 'owned' } },
        { path: 'collection/team', name: 'team', component: emptyGameView },
        { path: 'collection/skills', name: 'skills', component: emptyGameView },
        { path: 'settings', name: 'settings', component: emptyGameView },
        { path: 'discord', name: 'discord', component: emptyGameView },
      ],
    },
    { path: '/dashboard', name: 'dashboard', redirect: { name: 'collection' } },
  ],
  scrollBehavior(to, from, savedPosition) {
    if (savedPosition) return savedPosition
    if (to.hash) return { el: to.hash }
    if (to.path !== from.path) return { top: 0 }
  },
})

export default router
